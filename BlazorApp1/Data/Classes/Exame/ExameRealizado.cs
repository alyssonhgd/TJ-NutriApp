namespace BlazorApp1.Data.Classes.Exame
{
    public class ExameRealizado
    {
        public int Id { get; set; }

        public DateTime DataExame { get; set; }

        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        public List<ResultadoIndicador> Resultados { get; set; } = new();
    }

}
