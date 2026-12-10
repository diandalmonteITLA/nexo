using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.Services
{
    public sealed class SpanishIdentityErrorDescriber : IdentityErrorDescriber
    {
        internal const string EmailAlreadyRegistered = "Ya existe una cuenta con este correo. Si es tuya, inicia sesión.";

        public override IdentityError DefaultError() =>
            Describe("No pudimos completar la operación. Intenta de nuevo.");

        public override IdentityError ConcurrencyFailure() =>
            Describe("Los datos de la cuenta cambiaron mientras realizabas esta operación. Intenta de nuevo.");

        public override IdentityError PasswordMismatch() =>
            Describe("La contraseña actual es incorrecta.");

        public override IdentityError InvalidToken() =>
            Describe("El enlace de verificación es inválido o venció. Solicita uno nuevo.");

        public override IdentityError RecoveryCodeRedemptionFailed() =>
            Describe("El código de recuperación es inválido o ya fue usado.");

        public override IdentityError LoginAlreadyAssociated() =>
            Describe("Este método de inicio de sesión ya está vinculado a otra cuenta.");

        public override IdentityError InvalidUserName(string? userName) =>
            Describe("Ingresa un correo electrónico válido para tu cuenta.");

        public override IdentityError InvalidEmail(string? email) =>
            Describe("Ingresa un correo electrónico válido.");

        public override IdentityError DuplicateUserName(string userName) =>
            Describe(EmailAlreadyRegistered);

        public override IdentityError DuplicateEmail(string email) =>
            Describe(EmailAlreadyRegistered);

        public override IdentityError InvalidRoleName(string? role) =>
            Describe("Selecciona un tipo de cuenta válido.");

        public override IdentityError DuplicateRoleName(string role) =>
            Describe("Este tipo de cuenta ya existe.");

        public override IdentityError UserAlreadyHasPassword() =>
            Describe("Tu cuenta ya tiene una contraseña.");

        public override IdentityError UserLockoutNotEnabled() =>
            Describe("Esta cuenta no se puede bloquear temporalmente.");

        public override IdentityError UserAlreadyInRole(string role) =>
            Describe("La cuenta ya tiene asignado ese rol.");

        public override IdentityError UserNotInRole(string role) =>
            Describe("La cuenta no tiene asignado ese rol.");

        public override IdentityError PasswordTooShort(int length) =>
            Describe($"Usa al menos {length} caracteres en la contraseña.");

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Describe($"Usa al menos {uniqueChars} caracteres distintos en la contraseña.");

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Describe("Incluye al menos un símbolo, como ! o #.");

        public override IdentityError PasswordRequiresDigit() =>
            Describe("Incluye al menos un número.");

        public override IdentityError PasswordRequiresLower() =>
            Describe("Incluye al menos una letra minúscula.");

        public override IdentityError PasswordRequiresUpper() =>
            Describe("Incluye al menos una letra mayúscula.");

        private static IdentityError Describe(string description, [CallerMemberName] string code = "") =>
            new() { Code = code, Description = description };
    }
}
