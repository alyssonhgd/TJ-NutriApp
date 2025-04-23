using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Data.Classes
{
    public class Foto
    {
        [Key]
        public Guid Id { get; set; }
        public bool Avatar { get; set; } // Se for o avatar do usuário

        // Nome do arquivo (opcional, pode ser útil)
        public string? Nome { get; set; }

        // Tipo do conteúdo (ex: image/png, image/jpeg)
        public string? ContentType { get; set; }

        // A imagem em base64 (sem prefixo data:image/...)
        public string? DadosBase64 { get; set; }

        // Data de upload (opcional)
        public DateTime? DataUpload { get; set; }

        public Paciente? Paciente { get; set; } // Relacionamento com Paciente

        public Guid? PacienteId { get; set; } // Chave estrangeira para Paciente


    }
}
