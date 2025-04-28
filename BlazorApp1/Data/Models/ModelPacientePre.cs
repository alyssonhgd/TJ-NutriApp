using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Models
{
    public class ModelPacientePre
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite o nome completo do paciente.")]
        public string? Nome { get; set; }

        public string? Endereco { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data de nascimento do paciente.")]
        public DateTime? DataNascimento { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Selecione o Genero do Paciente.")]
        public Genero? Genero { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite um email.")]
        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "E-mail inválido.")]
        public string? Email { get; set; }


        [RegularExpression(@"\d{11}", ErrorMessage = "CPF deve conter 11 dígitos.")]
        public string? CPF { get; set; }


        public string? Instagram { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite um telefone celular.")]
        public string? Telefone { get; set; }

        public string Foto { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false, ErrorMessage = "Escolha um Plano.")]
        public PlanoAssinado? Plano { get; set; } = new PlanoAssinado();


        [Required(AllowEmptyStrings = false, ErrorMessage = "Defina um Horario Pretendido.")]
        public string? Horario_Pretendido { get; set; } = string.Empty; // Período pretendido para o acompanhamento

        public ModelPacientePre()
        {
            Nome = string.Empty;
            Endereco = string.Empty;
            Email = string.Empty;
            CPF = string.Empty;
            Instagram = string.Empty;
            Telefone = string.Empty;
            DataNascimento = DateTime.Now;
        }


    }

}
