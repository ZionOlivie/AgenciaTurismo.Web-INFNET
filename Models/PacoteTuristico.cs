using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }
        [Required, MinLength(3)]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public DateTime DataInicio { get; set; }
        [Required, Range(1, 100)]
        public int CapacidadeMaxima { get; set; }
        [Required]
        public decimal Preco { get; set; }
        public DateTime? DeletedAt { get; set; }
        public List<Destino> Destinos { get; set; } = new List<Destino>();
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}