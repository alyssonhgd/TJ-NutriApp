using BlazorApp1.Data.Classes;
using BlazorApp1.Data.Classes.Exame;

namespace BlazorApp1.Data.Models
{
    public class ModelExame
    {
        public DateTime DataExame { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        public List<ResultadoIndicador> Resultados { get; set; } = new();
    }
}
