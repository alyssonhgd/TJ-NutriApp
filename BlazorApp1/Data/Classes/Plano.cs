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
        public String TipoPlano { get; set; }
        public int PrazoRestante { get; set; }
        public bool Ativo { get; set; }
        public bool Cancelado { get; set; }
        public bool Vencido { get; set; }


        public int ObterPrazoRestante()
        {
            // Calcular prazo restante em memória, sem necessidade de consulta ao BD
            return (DataFinal - DateTime.Now).Days;
        }

        public bool PlanoEstaAtivo()
        {
            return Ativo && !Cancelado && !Vencido;
        }

        public bool PlanoEstaPertoDeVencer(int diasLimite = 7)
        {
            // Verifica se o plano está prestes a vencer, sem consultar o banco
            return ObterPrazoRestante() <= diasLimite && !Vencido;
        }



    }



    
    }
