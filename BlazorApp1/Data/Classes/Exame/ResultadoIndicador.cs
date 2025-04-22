namespace BlazorApp1.Data.Classes.Exame
{
    public class ResultadoIndicador
    {
        public Guid Id { get; set; }

        public Guid IndicadorId { get; set; }
        public Indicador? Indicador { get; set; }

        public double? Valor { get; set; }
        public bool? ResultadoPositivo { get; set; }

        public Guid ExameRealizadoId { get; set; }
        public ExameRealizado? ExameRealizado { get; set; }
    }

}
