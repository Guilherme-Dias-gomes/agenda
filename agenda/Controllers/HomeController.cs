using System.Diagnostics;
using System.Threading.Tasks;
using agenda.Models;
using agenda.Services.Agenda;
using Microsoft.AspNetCore.Mvc;

namespace agenda.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAgendaInterface _agendaInterface;

        public HomeController(IAgendaInterface agendaInterface)
        {
            _agendaInterface = agendaInterface;
        }

        public async Task<IActionResult> Index(string? pesquisar)
        {
            if (pesquisar == null)
            {
                var agenda = await _agendaInterface.GetAllAgendas();
                return View(agenda);
            }
            else
            {
                var agendar = await _agendaInterface.GetAgendaFiltro(pesquisar);
                return View(agendar);
            }

                return View();
        }

    }
}
