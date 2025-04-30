using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data.Classes;
using BlazorApp1.Data.Interfaces;


namespace BlazorApp1.Data.Servicos
{
    public class CheckinService : ICheckinService
    {
        private readonly ApplicationDbContext _context;

        public CheckinService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarCheckinAsync(Checkin checkin)
        {
            if (checkin == null) throw new ArgumentNullException(nameof(checkin));

            checkin.Id = Guid.NewGuid();
            _context.Checkins.Add(checkin);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarCheckinAsync(Checkin checkin)
        {
            if (checkin == null) throw new ArgumentNullException(nameof(checkin));

            _context.Checkins.Update(checkin);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Checkin>> BuscarCheckinsDoPacienteAsync(Guid  pacienteId)
        {
            return await _context.Checkins
                .Where(c => c.Paciente.Id == pacienteId)
                .OrderByDescending(c => c.Data)
                .ToListAsync();
        }

        public async Task<bool> ExcluirCheckinAsync(Guid checkinId)
        {
            var checkin = await _context.Checkins.FindAsync(checkinId);
            if (checkin == null) return false;

            _context.Checkins.Remove(checkin);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
