using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Data.Models
{
    public class ModelPaciente
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite o nome completo do paciente.")]
        public string? Nome { get; set; }

        public string? Endereco { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a data de nascimento do paciente.")]
        public DateTime? DataNascimento { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Selecione o Genero do Paciente.")]
        public Genero? Genero { get; set; }


        [RegularExpression(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$", ErrorMessage = "E-mail inválido.")]
        public string? Email { get; set; }


        [RegularExpression(@"\d{11}", ErrorMessage = "CPF deve conter 11 dígitos.")]
        public string? CPF { get; set; }


        public string? Instagram { get; set; }

        public string? Telefone { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Digite a condição fisica do paciente.")]
        public string? CondicaoFisica { get; set; }

        public string? Estrategia { get; set; }

        public ModelPlano? Plano { get; set; } = new ModelPlano();

        public string Foto { get; set; } = string.Empty;

        [Required(AllowEmptyStrings = false, ErrorMessage = "Selecione uma cor para a condição fisica!")]
        public string Cor { get; set; } = string.Empty;

        public string PlanoSolicitado { get; set; } = string.Empty;

        public string Horario_Atendimento { get; set; } = string.Empty; // Período pretendido para o acompanhamento

        public ModelPaciente()
        {
            Nome = string.Empty;
            Endereco = string.Empty;
            Email = string.Empty;
            CPF = string.Empty;
            Instagram = string.Empty;
            Telefone = string.Empty;
            CondicaoFisica = string.Empty;
            DataNascimento = DateTime.Now;
        }
    }

    public enum Genero
    {
        
        Masculino,
        Feminino,
        Outros
    }

    public enum Estrategias
    {
        [Display(Name = "Jejum Intermitente")]
        JejumIntermitente,

        [Display(Name = "Ciclo de carboidratos")]
        CicloDeCarboidratos,

        [Display(Name = "Low carb")]
        LowCarb,

        [Display(Name = "Vegetariana")]
        Vegetariana,

        [Display(Name = "Vegana")]
        Vegana
    }


}// End of file