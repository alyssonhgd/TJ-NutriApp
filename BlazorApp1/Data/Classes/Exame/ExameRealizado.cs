using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Classes.Exame
{
    public class ExameRealizado
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime DataExame { get; set; }

        public Guid PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        public List<ResultadoIndicador> Resultados { get; set; } = new();
    }

}
