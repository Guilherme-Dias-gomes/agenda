using agenda.Data;
using agenda.Dto;
using agenda.Models;
using Microsoft.EntityFrameworkCore;

namespace agenda.Services.Agenda
{
    public class AgendaService : IAgendaInterface

    {
        private readonly AppDbContext _context; 
        public AgendaService(AppDbContext context)
        {
            _context = context;
        }


        public async Task<AgendaModel> CreateAgenda(AgendaCreateDto agendaCreateDto)
        {
            try
            {
                var agenda = new AgendaModel
                {
                    Nome = agendaCreateDto.Nome,
                    Apelido = agendaCreateDto.Apelido,
                    Cpf = agendaCreateDto.Cpf,
                    Telefone = agendaCreateDto.Telefone,
                    Email = agendaCreateDto.Email
                };

                _context.Add(agenda);
                await _context.SaveChangesAsync();

                return agenda;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<AgendaModel> GetAgendaById(int id)
        {
            try
            {
                var agenda = _context.Agendas.FirstOrDefault(a => a.Id == id);
                if (agenda == null)
                {
                    throw new Exception("Agenda not found");
                }
                return Task.FromResult(agenda);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<AgendaModel>> GetAllAgendas()
        {
            try
            {
                return await _context.Agendas.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Task<AgendaModel> UpdateAgenda(int id, AgendaCreateDto agendaCreateDto)
        {
            try
            {
                var agenda = _context.Agendas.FirstOrDefault(a => a.Id == id);
                if (agenda == null)
                {
                    throw new Exception("Agenda not found");
                }
                agenda.Nome = agendaCreateDto.Nome;
                agenda.Apelido = agendaCreateDto.Apelido;
                agenda.Cpf = agendaCreateDto.Cpf;
                agenda.Telefone = agendaCreateDto.Telefone;
                agenda.Email = agendaCreateDto.Email;
                _context.Update(agenda);
                _context.SaveChanges();
                return Task.FromResult(agenda);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<AgendaModel> RemoverAgenda(int id)
        {
            try
            {
                var agenda = await _context.Agendas.FirstOrDefaultAsync(agendaBd => agendaBd.Id == id);
                _context.Remove(agenda);
                await _context.SaveChangesAsync();

                return agenda; 
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<AgendaModel>> GetAgendaFiltro(string? pesquisar)
        {
            try
            {
                var agenda = await _context.Agendas
                    .Where(agendaDb => agendaDb.Nome.Contains(pesquisar)).ToListAsync();
                return agenda;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
