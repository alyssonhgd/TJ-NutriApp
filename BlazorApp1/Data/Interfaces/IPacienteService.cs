using BlazorApp1.Data.Classes;

namespace BlazorApp1.Data.Interfaces
{
    public interface IPacienteService
    {
        Task<Paciente> AdicionarPacienteAsync(Paciente paciente);
        Task<Paciente> AtualizarPacienteAsync(Paciente paciente, Guid Id);
        Task<bool> ExcluirPacienteAsync(Guid pacienteId);
        Task<Paciente?> BuscarPacientePorIdAsync(Guid pacienteId);
        Task<List<Paciente>> BuscarTodosPacientesAsync();
        Task<List<Paciente>> BuscarPacientesPorNomeAsync(string nome);
    }
}
