namespace BlazorApp1.Data.Classes.Exame
{
    public class ResultadoIndicador
    {
        public int Id { get; set; }

        public int IndicadorId { get; set; }
        public Indicador? Indicador { get; set; }

        public double? Valor { get; set; }
        public bool? ResultadoPositivo { get; set; }

        public int ExameRealizadoId { get; set; }
        public ExameRealizado? ExameRealizado { get; set; }
    }

}
