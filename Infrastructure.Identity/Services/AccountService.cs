using Core.Application.DTOs.User;
using Core.Application.Interfaces;
using Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity.Services
{
    public class AccountService : IAccountService
    {
        // The in-memory store does not enforce Identity's unique index.
        private static readonly SemaphoreSlim[] RegistrationGates = Enumerable.Range(0, 32)
            .Select(_ => new SemaphoreSlim(1, 1))
            .ToArray();

        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccountService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto)
        {
            LoginResponseDto response = new()
            {
                Email = "",
                LastName = "",
                Name = "",
                UserName = "",
                HasError = false,
                Errors = []
            };

            var user = await _userManager.FindByNameAsync(loginDto.UserName.Trim());
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("El correo o la contraseña son incorrectos.");
                return response;
            }

            var result = await _signInManager.PasswordSignInAsync(user.UserName ?? "", loginDto.Password, false, true);

            if (!result.Succeeded)
            {
                response.HasError = true;
                if (result.IsLockedOut)
                {
                    response.Errors.Add("Tu cuenta está bloqueada temporalmente por varios intentos fallidos. Intenta de nuevo en 10 minutos.");
                }
                else
                {
                    response.Errors.Add("El correo o la contraseña son incorrectos.");
                }
                return response;
            }

            var rolesList = await _userManager.GetRolesAsync(user);

            response.Id = user.Id;
            response.Email = user.Email ?? "";
            response.UserName = user.UserName ?? "";
            response.Name = user.Name;
            response.LastName = user.LastName;
            response.IsVerified = true;
            response.Roles = rolesList.ToList();

            return response;
        }

        public async Task SignOutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<RegisterResponseDto> RegisterUser(RegisterUserDto registerUser)
        {
            var email = registerUser.Email.Trim();
            var normalizedEmail = _userManager.NormalizeName(email) ?? email;
            var hash = StringComparer.Ordinal.GetHashCode(normalizedEmail) & int.MaxValue;
            var gate = RegistrationGates[hash % RegistrationGates.Length];

            await gate.WaitAsync();
            try
            {
                return await CreateAccountAsync(registerUser, email);
            }
            finally
            {
                gate.Release();
            }
        }

        private async Task<RegisterResponseDto> CreateAccountAsync(RegisterUserDto registerUser, string email)
        {
            RegisterResponseDto response = new()
            {
                Email = "",
                LastName = "",
                Name = "",
                UserName = "",
                HasError = false,
                Errors = []
            };

            AppUser user = new()
            {
                Name = registerUser.Name,
                LastName = registerUser.LastName,
                Email = email,
                UserName = email,
                PhoneNumber = registerUser.Phone,
                EmailConfirmed = true
            };

            IdentityResult result;
            try
            {
                result = await _userManager.CreateAsync(user, registerUser.Password);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
            {
                // SQL Server rejects a second insert if both requests passed Identity's uniqueness check.
                response.HasError = true;
                response.Errors.Add(SpanishIdentityErrorDescriber.EmailAlreadyRegistered);
                return response;
            }

            if (!result.Succeeded)
            {
                response.HasError = true;
                response.Errors.AddRange(result.Errors.Select(error => error.Description).Distinct());
                return response;
            }

            var roleResult = await _userManager.AddToRoleAsync(user, registerUser.Role);
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                response.HasError = true;
                response.Errors.Add("No pudimos asignar el tipo de cuenta. Intenta registrarte de nuevo.");
                return response;
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            var rolesList = await _userManager.GetRolesAsync(user);
            response.Id = user.Id;
            response.Email = user.Email ?? "";
            response.UserName = user.UserName ?? "";
            response.Name = user.Name;
            response.LastName = user.LastName;
            response.IsVerified = true;
            response.Roles = rolesList.ToList();
            return response;
        }

        public async Task<List<UserDto>> GetAllUser()
        {
            var users = await _userManager.Users.ToListAsync();
            var listUsersDtos = new List<UserDto>();

            foreach (var item in users)
            {
                var roleList = await _userManager.GetRolesAsync(item);

                listUsersDtos.Add(new UserDto()
                {
                    Id = item.Id,
                    Email = item.Email ?? "",
                    LastName = item.LastName,
                    Name = item.Name,
                    UserName = item.UserName ?? "",
                    Phone = item.PhoneNumber,
                    IsVerified = true,
                    Role = roleList.FirstOrDefault() ?? ""
                });
            }

            return listUsersDtos;
        }

        public async Task<UserDto?> GetUserByUserName(string userName)
        {
            var user = await _userManager.FindByNameAsync(userName);
            if (user == null)
            {
                return null;
            }

            var rolesList = await _userManager.GetRolesAsync(user);

            return new UserDto()
            {
                Id = user.Id,
                Email = user.Email ?? "",
                LastName = user.LastName,
                Name = user.Name,
                UserName = user.UserName ?? "",
                Phone = user.PhoneNumber,
                IsVerified = true,
                Role = rolesList.FirstOrDefault() ?? ""
            };
        }

        public async Task<UserDto?> GetUserById(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            var rolesList = await _userManager.GetRolesAsync(user);

            return new UserDto()
            {
                Id = user.Id,
                Email = user.Email ?? "",
                LastName = user.LastName,
                Name = user.Name,
                UserName = user.UserName ?? "",
                Phone = user.PhoneNumber,
                IsVerified = true,
                Role = rolesList.FirstOrDefault() ?? ""
            };
        }

        public async Task<UserResponseDto> DeleteAsync(string id)
        {
            UserResponseDto response = new() { HasError = false, Errors = [] };
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("No hay cuenta registrada con este Id");
                return response;
            }

            await _userManager.DeleteAsync(user);
            return response;
        }

        public async Task<EditResponseDto> EditUser(EditUserDto editUser, bool? isCreated = false)
        {
            bool isNotCreated = !isCreated ?? false;
            EditResponseDto response = new()
            {
                Email = "",
                LastName = "",
                Name = "",
                UserName = "",
                HasError = false,
                Errors = []
            };

            var userWithSameUserName = await _userManager.Users
                .FirstOrDefaultAsync(w => w.UserName == editUser.Email && w.Id != editUser.Id);

            if (userWithSameUserName != null)
            {
                response.HasError = true;
                response.Errors.Add($"El email {editUser.Email} ya esta en el sistema");
                return response;
            }

            var user = await _userManager.FindByIdAsync(editUser.Id);
            if (user == null)
            {
                response.HasError = true;
                response.Errors.Add("No hay cuenta registrada con este Id");
                return response;
            }

            user.Name = editUser.Name;
            user.LastName = editUser.LastName;
            user.UserName = editUser.Email;
            user.Email = editUser.Email;
            user.EmailConfirmed = true;
            user.PhoneNumber = editUser.Phone;

            if (!string.IsNullOrWhiteSpace(editUser.Password) && isNotCreated)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resultChange = await _userManager.ResetPasswordAsync(user, token, editUser.Password);

                if (resultChange != null && !resultChange.Succeeded)
                {
                    response.HasError = true;
                    response.Errors.AddRange(resultChange.Errors.Select(s => s.Description));
                    return response;
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                var rolesList = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, rolesList.ToList());
                await _userManager.AddToRoleAsync(user, editUser.Role);

                var updatedRolesList = await _userManager.GetRolesAsync(user);

                response.Id = user.Id;
                response.Email = user.Email ?? "";
                response.UserName = user.UserName ?? "";
                response.Name = user.Name;
                response.LastName = user.LastName;
                response.Roles = updatedRolesList.ToList();

                return response;
            }

            response.HasError = true;
            response.Errors.AddRange(result.Errors.Select(s => s.Description));
            return response;
        }
    }
}
