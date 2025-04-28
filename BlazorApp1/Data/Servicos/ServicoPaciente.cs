using BlazorApp1.Data.Classes;
using BootstrapBlazor.Components;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BlazorApp1.Data.Servicos
{
    public class ServicoPaciente : IPacienteService
    {

        private readonly ApplicationDbContext _context;

        public ServicoPaciente? servicoPaciente;

        public ServicoPaciente(ApplicationDbContext context)
        {
            _context = context;
        }

        // Adicionar um novo paciente
        public async Task<Paciente> AdicionarPacienteAsync(Paciente paciente)
        {
            // Verificar se o paciente já existe, por exemplo, por CPF ou Email
            var pacienteExistente = await _context.Pacientes
                .FirstOrDefaultAsync(p => p.CPF == paciente.CPF || p.Email == paciente.Email);

            if (pacienteExistente != null)
            {
                throw new InvalidOperationException("Já existe um paciente com o mesmo CPF ou Email.");
            }

            _context.Pacientes.Add(paciente);
            await _context.SaveChangesAsync();

            return paciente;
        }

        // Atualizar um paciente existente
        public async Task<Paciente> AtualizarPacienteAsync(Paciente paciente, Guid Id)
        {
            System.Console.WriteLine("Antes da busca");

            Paciente pacienteExistente = await _context.Pacientes.FirstOrDefaultAsync(a => a.Id == Id);

            System.Console.WriteLine($"Paciente encontrado: {(pacienteExistente != null ? "Sim" : "Não")}");

            // Buscar paciente, garantindo que ele foi carregado do contexto


            if (pacienteExistente == null)
            {
                throw new KeyNotFoundException("Paciente não encontrado.");
            }

            // Atualizar os campos do paciente
            pacienteExistente.Nome = paciente.Nome;
            pacienteExistente.Endereco = paciente.Endereco;
            pacienteExistente.DataNascimento = paciente.DataNascimento;
            pacienteExistente.Genero = paciente.Genero;
            pacienteExistente.Email = paciente.Email;
            pacienteExistente.CPF = paciente.CPF;
            pacienteExistente.Instagram = paciente.Instagram;
            pacienteExistente.Telefone = paciente.Telefone;
            pacienteExistente.FotoId = paciente.FotoId;
            pacienteExistente.DataInicioAcompanhamento = paciente.DataInicioAcompanhamento;
            pacienteExistente.DataFinalAcompanhamento = paciente.DataFinalAcompanhamento;
            pacienteExistente.CondicaoFisica = paciente.CondicaoFisica;
            pacienteExistente.Estrategia = paciente.Estrategia;
            pacienteExistente.PlanoId = paciente.PlanoId;
            pacienteExistente.Avatar = paciente.Avatar;

            await _context.SaveChangesAsync();

            return pacienteExistente;
        }

        // Excluir um paciente
        public async Task<bool> ExcluirPacienteAsync(Guid pacienteId)
        {
            var pacienteExistente = await _context.Pacientes
                .FirstOrDefaultAsync(p => p.Id == pacienteId);

            if (pacienteExistente == null)
            {
                throw new KeyNotFoundException("Paciente não encontrado.");
            }

            _context.Pacientes.Remove(pacienteExistente);
            await _context.SaveChangesAsync();

            return true;
        }

        // Buscar um paciente por Id
        public async Task<Paciente?> BuscarPacientePorIdAsync(Guid pacienteId)
        {
            return await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == pacienteId);
        }

        // Buscar todos os pacientes
        public async Task<List<Paciente>> BuscarTodosPacientesAsync()
        {
            return await _context.Pacientes
                .Include(p => p.Foto) // Caso precise de informações relacionadas
                .Include(p => p.Plano) // Caso precise de informações relacionadas
                .ToListAsync();
        }

        // Buscar pacientes por nome
        public async Task<List<Paciente>> BuscarPacientesPorNomeAsync(string nome)
        {
            // Realiza a busca ignorando maiúsculas/minúsculas
            return await _context.Pacientes
                .Where(p => p.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase))
                .Include(p => p.Foto) // Caso precise de informações relacionadas
                .ToListAsync();
        }
    }
}
