using BlazorApp1.Data.Classes;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Data.Servicos
{
    public class FotoService : IFotoService
    {
        private readonly ApplicationDbContext _context;

        public FotoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Foto> AdicionarFotoAsync(Foto foto)
        {
            foto.Id = Guid.NewGuid();
            foto.DataUpload ??= DateTime.UtcNow;

            _context.Fotos.Add(foto);
            await _context.SaveChangesAsync();

            return foto;
        }

        public async Task<Foto?> BuscarFotoPorIdAsync(Guid id)
        {
            return await _context.Fotos.FindAsync(id);
        }

        public async Task<List<Foto>> ListarFotosAsync()
        {
            return await _context.Fotos.ToListAsync();
        }

        public async Task<Foto> AtualizarFotoAsync(Foto foto)
        {
            var existente = await _context.Fotos.FindAsync(foto.Id);

            if (existente == null)
                throw new KeyNotFoundException("Foto não encontrada.");

            existente.Nome = foto.Nome;
            existente.Avatar = foto.Avatar;
            existente.ContentType = foto.ContentType;
            existente.DadosBase64 = foto.DadosBase64;
            existente.DataUpload = foto.DataUpload ?? DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existente;
        }



        public async Task<Foto> AtualizarFotoAvatarAsync(Foto foto, Guid Id)
        {
            var existente = await _context.Fotos.FirstOrDefaultAsync(f => f.PacienteId == Id);

            if (existente == null)
                throw new KeyNotFoundException("Foto não encontrada.");

            existente.Nome = foto.Nome;
            existente.Avatar = foto.Avatar;
            existente.ContentType = foto.ContentType;
            existente.DadosBase64 = foto.DadosBase64;
            existente.DataUpload = foto.DataUpload ?? DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> ExcluirFotoAsync(Guid id)
        {
            var existente = await _context.Fotos.FindAsync(id);

            if (existente == null)
                return false;

            _context.Fotos.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Foto?> BuscarAvatarPorPacienteIdAsync(Guid pacienteId)
        {
            return await _context.Fotos
                .Where(f => f.PacienteId == pacienteId && f.Avatar)
                .FirstOrDefaultAsync();
        }
    }
}
