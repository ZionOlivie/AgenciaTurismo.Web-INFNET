using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres")]
        public string Nome { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();
        public DateTime? DeletedAt { get; set; }
    }
}