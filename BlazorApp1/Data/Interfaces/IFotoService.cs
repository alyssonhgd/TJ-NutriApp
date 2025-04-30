using BlazorApp1.Data.Classes;

namespace BlazorApp1.Data.Interfaces
{
    public interface IFotoService
    {
        Task<Foto> AdicionarFotoAsync(Foto foto);
        Task<Foto?> BuscarFotoPorIdAsync(Guid id);
        Task<List<Foto>> ListarFotosAsync();
        Task<Foto> AtualizarFotoAsync(Foto foto);
        Task<bool> ExcluirFotoAsync(Guid id);

        Task<Foto?> BuscarAvatarPorPacienteIdAsync(Guid pacienteId);

        Task<Foto> AtualizarFotoAvatarAsync(Foto foto, Guid Id);
    }
}
