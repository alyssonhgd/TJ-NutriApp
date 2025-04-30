using BlazorApp1.Data.Classes;

namespace BlazorApp1.Data.Interfaces
{
    public interface ICheckinService
    {
        Task AdicionarCheckinAsync(Checkin checkin);
        Task AtualizarCheckinAsync(Checkin checkin);
        Task<List<Checkin>> BuscarCheckinsDoPacienteAsync(Guid pacienteId);
        Task<bool> ExcluirCheckinAsync(Guid checkinId);
    }
}
