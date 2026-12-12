using System.ComponentModel.DataAnnotations;

namespace ControlProduccion.Api.DTOs.Auth;

public class LoginRequestDto
{
    [Required(ErrorMessage = "El número de empleado es obligatorio.")]
    public string NumeroEmpleado { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}