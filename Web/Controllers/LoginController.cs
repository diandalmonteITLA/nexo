using Core.Application.DTOs.User;
using Core.Application.Interfaces;
using Core.Application.ViewModels.Login;
using Core.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class LoginController : Controller
    {
        private readonly IAccountService _accountService;

        public LoginController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectBasedOnRole(User.Identity.Name ?? string.Empty);
            }

            return View(new LoginViewModel { UserName = string.Empty, Password = string.Empty });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Password = string.Empty;
                return View(vm);
            }

            var userDto = await _accountService.AuthenticateAsync(new LoginDto
            {
                UserName = vm.UserName,
                Password = vm.Password
            });

            if (userDto != null && !userDto.HasError)
            {
                var redirect = RedirectToRoleHome(userDto.Roles);
                if (redirect != null)
                {
                    return redirect;
                }

                ModelState.AddModelError(string.Empty, "Tu cuenta no tiene asignado un rol válido.");
                vm.Password = string.Empty;
                return View(vm);
            }

            foreach (var error in userDto?.Errors ?? [])
            {
                ModelState.AddModelError(string.Empty, error);
            }

            vm.Password = string.Empty;
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectBasedOnRole(User.Identity.Name ?? string.Empty);
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectBasedOnRole(User.Identity.Name ?? string.Empty);
            }

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // Lista de roles permitidos para evitar personas enviando como rol "Admin"
            var allowedRoles = new[] { Roles.Professional.ToString(), Roles.Client.ToString() };
            if (!allowedRoles.Contains(vm.Role))
            {
                ModelState.AddModelError(nameof(vm.Role), "Selecciona un tipo de cuenta válido.");
                return View(vm);
            }

            var response = await _accountService.RegisterUser(new RegisterUserDto
            {
                Name = vm.Name,
                LastName = vm.LastName,
                Email = vm.Email,
                Password = vm.Password,
                Phone = vm.Phone,
                Role = vm.Role
            });

            if (!response.HasError)
            {
                var redirect = RedirectToRoleHome(response.Roles);
                if (redirect != null)
                {
                    return redirect;
                }
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in response.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _accountService.SignOutAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> AccessDenied()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _accountService.GetUserByUserName(User.Identity.Name ?? string.Empty);
                ViewBag.CurrentRol = user?.Role ?? string.Empty;
                return View();
            }

            return RedirectToAction(nameof(Index));
        }

        #region Private Helpers

        private async Task<IActionResult> RedirectBasedOnRole(string userName)
        {
            var user = await _accountService.GetUserByUserName(userName);

            if (user != null)
            {
                var redirect = RedirectToRoleHome([user.Role]);
                if (redirect != null)
                {
                    return redirect;
                }
            }

            return View(new LoginViewModel { UserName = string.Empty, Password = string.Empty });
        }

        private IActionResult? RedirectToRoleHome(IEnumerable<string>? roles)
        {
            if (roles == null)
            {
                return null;
            }

            if (roles.Contains(Roles.Admin.ToString()))
            {
                return RedirectToAction("Reviews", "Admin");
            }

            if (roles.Contains(Roles.Professional.ToString()))
            {
                return RedirectToAction("Index", "Professional");
            }

            if (roles.Contains(Roles.Client.ToString()))
            {
                return RedirectToAction("Index", "Client");
            }

            return null;
        }

        #endregion
    }
}
