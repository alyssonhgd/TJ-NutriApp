namespace BlazorApp1.Data.Classes.Exame
{
    public class GrupoIndicador
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<Indicador> Indicadores { get; set; } = new();
    }
}
