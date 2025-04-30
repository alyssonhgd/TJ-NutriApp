using BlazorApp1.Data.Classes;

namespace BlazorApp1.Data.Interfaces
{
    public interface IPlanoService
    {
        Task<List<Plano>> ListarPlanosAsync();
        Task<Plano> ObterPlanoPorIdAsync(Guid id);
        Task AdicionarPlanoAsync(Plano plano);
        Task AtualizarPlanoAsync(Plano plano);
        Task ExcluirPlanoAsync(Guid id);

        Task<List<Plano>> BuscarTodosPlanosAsync();
    }

}
