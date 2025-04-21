namespace BlazorApp1.Data.Models
{
    public class ModelResultadoIndicador
    {

        public int IndicadorId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Unidade { get; set; } = string.Empty;

        public double? Valor { get; set; }
        public bool? ResultadoPositivo { get; set; }

    }
}
