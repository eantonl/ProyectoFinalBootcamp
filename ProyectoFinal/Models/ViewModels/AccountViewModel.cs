/*
    AccountViewModel.cs
    ViewModel que agrupa los modelos de registro y login para la gestión de cuentas.
    Incluye validaciones para los datos de usuario y autenticación.
*/

using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal.Models.ViewModels
{
    // ViewModel principal para la gestión de cuenta (registro y login)
    public class AccountViewModel
    {
        // ViewModel para registro
        public required RegisterViewModel Register { get; set; }
        // ViewModel para login
        public required LoginViewModel Login { get; set; }
    }

    // ViewModel para el registro de usuario
    public class RegisterViewModel
    {
        [Required]
        [StringLength(20, ErrorMessage = "El nombre de usuario debe tener como máximo 20 caracteres.")]
        [RegularExpression(@"^\S+$", ErrorMessage = "El nombre de usuario no puede contener espacios.")]
        public required string UserName { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public required string Correo { get; set; }

        [Required]
        [StringLength(32, MinimumLength = 9, ErrorMessage = "La contraseña debe tener entre 9 y 32 caracteres")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^A-Za-z0-9]).{9,32}$", ErrorMessage = "La contraseña debe contener mayúscula, minúscula y un símbolo.")]
        public required string Password { get; set; }
    }

    // ViewModel para el login de usuario
    public class LoginViewModel
    {
        [Required]
        [EmailAddress(ErrorMessage = "Formato de correo inválido")]
        public required string Correo { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
