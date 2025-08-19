using agenda.Dto;
using agenda.Models;

namespace agenda.Services.Agenda
{
    public interface IAgendaInterface
    {
        Task<AgendaModel> CreateAgenda(AgendaCreateDto agendaCreateDto);
        Task<List<AgendaModel>> GetAllAgendas();
        Task<AgendaModel> GetAgendaById(int id);
        Task<AgendaModel> UpdateAgenda(int id, AgendaCreateDto agendaCreateDto);
        Task<AgendaModel> RemoverAgenda(int id);
        Task<List<AgendaModel>> GetAgendaFiltro(string? pesquisar);
    }
}
