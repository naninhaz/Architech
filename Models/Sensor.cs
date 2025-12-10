using System.ComponentModel.DataAnnotations;

namespace architech.Models
{
    public class Sensor
    {
        public int Id { get; set; }

        [Display(Name = "Nome da Sala")]
        [Required(ErrorMessage = "O nome da sala é obrigatório")]
        public string? NomeSala { get; set; } // Ex: Sala Principal

        [Required]
        public double Temperatura { get; set; } // Ex: 22.5

        public string? Status { get; set; } // Ex: Ideal, Alerta
        
        public string? CorStatus { get; set; } // Ex: #00ff00 (Verde)

        public DateTime DataLeitura { get; set; } = DateTime.Now;
    }
}