namespace BlazorApp1.Data.Classes.Exame
{
    public class Indicador
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Unidade { get; set; } = string.Empty;
        public string? ValorReferencia { get; set; }

        public Guid GrupoIndicadorId { get; set; }
        public GrupoIndicador? Grupo { get; set; }
    }

}
