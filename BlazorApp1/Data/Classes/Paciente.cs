using BlazorApp1.Data.Classes.Exame;
using BlazorApp1.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Classes
{
    public class Paciente
    {

        public string? Nome { get; set; }
        public string? Endereco { get; set; }
        public DateTime DataNascimento { get; set; }
        public Genero Genero { get; set; }
        public string? Email { get; set; }
        public string? CPF { get; set; }
        public string? Instagram { get; set; }
        public string? Telefone { get; set; }
        public DateTime DataInicioAcompanhamento { get; set; }
        public DateTime? DataFinalAcompanhamento { get; set; }
        public string? CondicaoFisica { get; set; }
        public string? Estrategia { get; set; }
        public Plano? Plano { get; set; }
        public List<ResultadoIndicador> ResultadoIndicadores { get; set; } = [];
    }
}
