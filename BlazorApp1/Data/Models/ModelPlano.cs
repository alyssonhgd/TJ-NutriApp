using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Models
{
    public class ModelPlano
    {
        public PlanoAssinado PlanoEscolhido { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data de Inicio do acompanhamento."), DataType(DataType.Date)]
        public DateTime DataInicio { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data Final do acompanhamento.")]
        public DateTime DataFinal { get; set; }

        public ModelPlano()
        {
            DataInicio = DateTime.Now;
            DataFinal = DateTime.Now;
            
        }
    }

    public enum PlanoAssinado
    {
        Mensal,
        Trimestral,
        Semestral
    }
}
