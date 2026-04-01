using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models
{
    public class Destino
    {
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; } = string.Empty;
        [Required]
        public string Pais { get; set; } = string.Empty;
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico? PacoteTuristico { get; set; }
    }
}