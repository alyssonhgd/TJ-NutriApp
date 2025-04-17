using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Models
{
    public class ModelPaciente
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite o nome completo do paciente.")]
        public string? Nome { get; set; }

        public string? Endereco { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data de nascimento do paciente.")]
        public DateTime DataNascimento { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Selecione o Genero do Paciente.")]
        public Genero Genero { get; set; }


        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; }


        [RegularExpression(@"\d{11}", ErrorMessage = "CPF deve conter 11 dígitos.")]
        public string? CPF { get; set; }


        public string? Instagram { get; set; }

        public string? Telefone { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data de Inicio do acompanhamento."), DataType(DataType.Date)]
        public DateTime DataInicioAcompanhamento { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data Final do acompanhamento.")]
        public DateTime? DataFinalAcompanhamento { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a condição fisica do paciente.")]
        public string? CondicaoFisica { get; set; }


        public PlanoAssinado Plano { get; set; }

        public ModelPaciente()
        {
            Nome = string.Empty;
            Endereco = string.Empty;
            Email = string.Empty;
            CPF = string.Empty;
            Instagram = string.Empty;
            Telefone = string.Empty;
            CondicaoFisica = string.Empty;
            DataInicioAcompanhamento = DateTime.Now;
            DataFinalAcompanhamento = DateTime.Now;
            DataNascimento = DateTime.Now;
        }
    }

    public enum Genero
    {
        Masculino,
        Feminino,
        Outros
    }

    public enum PlanoAssinado
    {
        Mensal,
        Trimestral,
        Semestral
    }


}// End of file