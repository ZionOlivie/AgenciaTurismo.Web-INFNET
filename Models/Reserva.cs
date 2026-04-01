using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }
        [Required]
        public DateTime DataReserva { get; set; } = DateTime.Now;
        [Required, Range(1, 10)]
        public int QuantidadeParticipantes { get; set; }
    }
}