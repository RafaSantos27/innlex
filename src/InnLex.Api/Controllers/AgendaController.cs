using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Api.Services;
using InnLex.Api.ViewModels.Agenda;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
    public class AgendaController : MainController
    {
        private readonly IAgendaQueries _agendaQueries;
        private readonly IAgendaService _agendaService;

        public AgendaController(
			IAgendaQueries agendaQueries,
            IAgendaService agendaService,
            INotificator notificador,
			IAspNetUser user) : base(notificador, user)
        {
			_agendaQueries = agendaQueries;
            _agendaService = agendaService;
        }

		[HttpGet("{from}/{to}")]
		public IActionResult Get(DateTime from, DateTime to)
		{
			var agendas = _agendaQueries.Agendas(from, to);

			return CustomResponse(agendas);
		}

        [HttpPost("tarefa")]
        public IActionResult AddTarefa([FromBody] AddTarefaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.AddTarefa(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("tarefa")]
        public IActionResult UpdateTarefa([FromBody] UpdateTarefaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdateTarefa(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("tarefa/alterar-datas")]
        public IActionResult UpdateTarefaAlterarDatas([FromBody] AlterarDatasViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdateTarefa(viewModel);

            return CustomResponse(data);
        }

        [HttpGet("tarefa/{id:guid}")]
        public IActionResult GetTarefa(Guid id)
        {
            var data = _agendaQueries.GetTarefa(id);

            return CustomResponse(data);
        }

        [HttpDelete("tarefa/{id:guid}")]
        public IActionResult DeleteTarefa(Guid id)
        {
            _agendaService.DeleteTarefa(id);

            return CustomResponse();
        }

        [HttpPost("prazo")]
        public IActionResult AddPrazo([FromBody] AddPrazoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.AddPrazo(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("prazo")]
        public IActionResult UpdatePrazo([FromBody] UpdatePrazoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdatePrazo(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("prazo/alterar-datas")]
        public IActionResult UpdatePrazoAlterarDatas([FromBody] AlterarDatasViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdatePrazo(viewModel);

            return CustomResponse(data);
        }

        [HttpGet("prazo/{id:guid}")]
        public IActionResult GetPrazo(Guid id)
        {
            var data = _agendaQueries.GetPrazo(id);

            return CustomResponse(data);
        }

        [HttpDelete("prazo/{id:guid}")]
        public IActionResult DeletePrazo(Guid id)
        {
            _agendaService.DeletePrazo(id);

            return CustomResponse();
        }

        [HttpPost("evento")]
        public IActionResult AddEvento([FromBody] AddEventoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.AddEvento(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("evento")]
        public IActionResult UpdateEvento([FromBody] UpdateEventoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdateEvento(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("evento/alterar-datas")]
        public IActionResult UpdateEventoAlterarDatas([FromBody] AlterarDatasViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdateEvento(viewModel);

            return CustomResponse(data);
        }

        [HttpGet("evento/{id:guid}")]
        public IActionResult GetEvento(Guid id)
        {
            var data = _agendaQueries.GetEvento(id);

            return CustomResponse(data);
        }

        [HttpDelete("evento/{id:guid}")]
        public IActionResult DeleteEvento(Guid id)
        {
            _agendaService.DeleteEvento(id);

            return CustomResponse();
        }

        [HttpPost("audiencia")]
        public IActionResult AddAudiencia([FromBody] AddAudienciaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.AddAudiencia(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("audiencia")]
        public IActionResult UpdateAudiencia([FromBody] UpdateAudienciaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdateAudiencia(viewModel);

            return CustomResponse(data);
        }

        [HttpPut("audiencia/alterar-datas")]
        public IActionResult UpdateAudienciaAlterarDatas([FromBody] AlterarDatasViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _agendaService.UpdateAudiencia(viewModel);

            return CustomResponse(data);
        }

        [HttpGet("audiencia/{id:guid}")]
        public IActionResult GetAudiencia(Guid id)
        {
            var data = _agendaQueries.GetAudiencia(id);

            return CustomResponse(data);
        }

        [HttpDelete("audiencia/{id:guid}")]
        public IActionResult DeleteAudiencia(Guid id)
        {
            _agendaService.DeleteAudiencia(id);

            return CustomResponse();
        }

        [HttpGet("buscar-caso-atendimento")]
        public IActionResult BuscarCasoAtendimento([FromQuery] string termo)
        {
            var data = _agendaQueries.BuscarCasoAtendimento(termo);

            return CustomResponse(data);
        }
    }
}
