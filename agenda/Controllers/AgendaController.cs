using agenda.Dto;
using agenda.Services.Agenda;
using Microsoft.AspNetCore.Mvc;

namespace agenda.Controllers
{
    public class AgendaController : Controller
    {
        private readonly IAgendaInterface _agendaInterface;

        public AgendaController(IAgendaInterface agendaInterface) 
        {
            _agendaInterface = agendaInterface;
        }

        public async Task<IActionResult> Index()
        {
            var agendas = await _agendaInterface.GetAllAgendas();
            return View(agendas);
        }

        public IActionResult Cadastrar()
        {
            return View();
        }

        public async Task<IActionResult> Editar(int id)
        {
            var agenda = await _agendaInterface.GetAgendaById(id);
            if (agenda == null)
            {
                return NotFound();
            }
            return View(agenda);
        }  

        public async Task<IActionResult> Remover(int id)
        {
            var agenda = await _agendaInterface.RemoverAgenda(id);
            return RedirectToAction("Index", "Agenda");
        }



        [HttpPost]
        public async Task<IActionResult> Cadastrar(AgendaCreateDto agendaCreateDto)
        {
            if (ModelState.IsValid) 
            {
                await _agendaInterface.CreateAgenda(agendaCreateDto);
                return RedirectToAction("Index", "Agenda");
            }

            return View(agendaCreateDto);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(int id, AgendaCreateDto agendaCreateDto)
        {
            if (ModelState.IsValid)
            {
                var updatedAgenda = await _agendaInterface.UpdateAgenda(id, agendaCreateDto);
                if (updatedAgenda == null)
                {
                    return NotFound();
                }
                return RedirectToAction("Index", "Agenda");
            }
            return View(agendaCreateDto);
        }

    }
}
