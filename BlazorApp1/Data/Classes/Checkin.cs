namespace BlazorApp1.Data.Classes
{
    public class Checkin
    {
        public Guid Id { get; set; }
        public int PacienteId { get; set; }

        public DateTime Data { get; set; }

        public string? Observacao { get; set; }

        // Indicadores (valores de 0 a 10)
        public decimal Treino { get; set; }
        public decimal Luxos { get; set; }
        public decimal Fome { get; set; }
        public decimal Motivacao { get; set; }
        public decimal DesejoFurarDieta { get; set; }
        public decimal Saciedade { get; set; }
        public decimal Humor { get; set; }
        public decimal Sono { get; set; }
        public decimal Recuperacao { get; set; }
        public decimal Digestao { get; set; }
        public decimal Performance { get; set; }
        public decimal Estresse { get; set; }
        public decimal NotaSemana { get; set; }

        // Peso (pode ser tratado como decimal para permitir frações, ex: 70.5 kg)
        public decimal Peso { get; set; }

        // Navegação (opcional, útil se estiver usando EF Core)
        public Paciente Paciente { get; set; } // Now explicitly refers to the type
    }
}
