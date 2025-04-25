using BlazorApp1.Data.Classes.Exame;
using BlazorApp1.Data.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Classes
{
    public class Paciente
    {
        [Key]
        public Guid Id { get; set; }
        public string? Nome { get; set; }
        public string? Endereco { get; set; }
        public DateTime? DataNascimento { get; set; }
        public Genero? Genero { get; set; }
        public string? Email { get; set; }
        public string? CPF { get; set; }
        public string? Instagram { get; set; }
        public string? Telefone { get; set; }
        public bool Pre_Cadastro { get; set; } = false; // Indica se o paciente está em pré-cadastro
        public String Cor { get; set; } = string.Empty; // Cor do corpo (opcional)
        public string Avatar { get; set; } = string.Empty; // URL ou caminho para a imagem do avatar
        public Foto? Foto { get; set; }
        public Guid? FotoId { get; set; } // FK para associar com outro objeto, ex: UsuarioId (opcional)
        public String Horario_Atendimento { get; set; } = string.Empty; // Período pretendido para o acompanhamento

        public DateTime DataInicioAcompanhamento { get; set; }
        public DateTime? DataFinalAcompanhamento { get; set; }
        public string? CondicaoFisica { get; set; }
        public string? Estrategia { get; set; }
        public Plano? Plano { get; set; }
        public Guid? PlanoId { get; set; } // FK para associar com outro objeto, ex: UsuarioId (opcional)
        public List<ResultadoIndicador> ResultadoIndicadores { get; set; } = [];
    }
}
