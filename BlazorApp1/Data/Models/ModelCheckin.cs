using BlazorApp1.Data.Classes;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Models
{
    public class ModelCheckin
    {

        [Key]
        public Guid Id { get; set; }

        [ForeignKey("Paciente")]
        public int PacienteId { get; set; }

        [Required]
        public DateTime Data { get; set; }

        [Required]
        [StringLength(1000)]
        public string? Observacao { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Treino { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Luxos { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Fome { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Motivacao { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal DesejoFurarDieta { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Saciedade { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Humor { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Sono { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Recuperacao { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Digestao { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Performance { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal Estresse { get; set; }

        [Required]
        [Range(0, 10)]
        public decimal NotaSemana { get; set; }

        [Required]
        [Range(0, 500)] // Faixa ampla para pesos, ajuste conforme necessário
        public decimal Peso { get; set; }

        public Paciente Paciente { get; set; }
    }
}
