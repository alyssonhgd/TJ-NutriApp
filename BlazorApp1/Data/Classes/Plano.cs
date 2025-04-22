using BlazorApp1.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Classes
{
    public class Plano
    {
        [Key]
        public Guid Id { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFinal { get; set; }
        public PlanoAssinado TipoPlano { get; set; }
        public int PrazoRestante { get; set; }
        public bool Ativo { get; set; }
        public bool Cancelado { get; set; }
        public bool Vencido { get; set; }

    }
}
