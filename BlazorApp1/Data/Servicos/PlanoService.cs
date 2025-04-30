using BlazorApp1.Data.Classes;
using BlazorApp1.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data.Servicos
{
    public class PlanoService : IPlanoService
    {
        private readonly ApplicationDbContext _context;

        public PlanoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Plano>> ListarPlanosAsync()
        {
            return await _context.Set<Plano>().ToListAsync();
        }

        public async Task<Plano> ObterPlanoPorIdAsync(Guid id)
        {
            return await _context.Set<Plano>().FindAsync(id);
        }

        public async Task AdicionarPlanoAsync(Plano plano)
        {
            plano.Id = Guid.NewGuid();
            plano.Ativo = true;
            plano.Cancelado = false;
            plano.Vencido = plano.DataFinal < DateTime.Today;
            plano.PrazoRestante = (plano.DataFinal - DateTime.Today).Days;

            _context.Set<Plano>().Add(plano);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarPlanoAsync(Plano plano)
        {
            var existente = await _context.Set<Plano>().FindAsync(plano.Id);
            if (existente != null)
            {
                if (DateTime.Today <= plano.DataFinal)
                {
                    plano.Ativo = true;
                }
                else
                {
                    plano.Ativo = false;
                }
                    plano.Vencido = plano.DataFinal < DateTime.Today;
                plano.PrazoRestante = (plano.DataFinal - DateTime.Today).Days;

                _context.Entry(existente).CurrentValues.SetValues(plano);
                await _context.SaveChangesAsync();
            }
        }

        public async Task ExcluirPlanoAsync(Guid id)
        {
            var plano = await _context.Set<Plano>().FindAsync(id);
            if (plano != null)
            {
                _context.Set<Plano>().Remove(plano);
                await _context.SaveChangesAsync();
            }
        }

        public async Task VerificarVencimentosAsync()
        {
            var planos = await _context.Set<Plano>().ToListAsync();

            foreach (var plano in planos)
            {
                var vencido = plano.DataFinal < DateTime.Today;
                plano.Vencido = vencido;
                plano.Ativo = !vencido && !plano.Cancelado;
                plano.PrazoRestante = (plano.DataFinal - DateTime.Today).Days;
            }

            await _context.SaveChangesAsync();
        }

        public async Task RenovarPlanoAsync(Guid id, int diasAdicionais)
        {
            var plano = await _context.Set<Plano>().FindAsync(id);
            if (plano != null)
            {
                plano.DataInicio = DateTime.Today;
                plano.DataFinal = DateTime.Today.AddDays(diasAdicionais);
                plano.Vencido = false;
                plano.Cancelado = false;
                plano.Ativo = true;
                plano.PrazoRestante = diasAdicionais;

                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Plano>> BuscarTodosPlanosAsync()
        {
            return await _context.Planos.ToListAsync();
        }
    }

}
