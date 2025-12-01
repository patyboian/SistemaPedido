using System.ComponentModel.DataAnnotations;

namespace SistemaPedidos.Models
{
    public record LoginRequest([Required] string Username, [Required] string Password);
}