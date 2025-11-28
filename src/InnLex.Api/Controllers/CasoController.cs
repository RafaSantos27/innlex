using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Api.Services;
using InnLex.Api.ViewModels.Casos;
using InnLex.Data.Query.Models;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
	public class CasoController : MainController
    {
        private readonly ICasoQueries _casoQueries;
        private readonly ICasoService _casoService;

        public CasoController(ICasoQueries casoQueries,
							  ICasoService casoService,
							  INotificator notificador,
							  IAspNetUser user) : base(notificador, user)
        {
            _casoQueries = casoQueries;
            _casoService = casoService;
        }

        [HttpPost("list")]
        public IActionResult List(TableFilterModel args)
        {
            var data = _casoQueries.GetList(args);

            return CustomResponse(data);
        }

		[HttpPost("list/{id:guid}")]
		public IActionResult ListPorPessoa(Guid id, [FromBody]TableFilterModel args)
        {
            var data = _casoQueries.GetListPorPessoa(id, args);

            return CustomResponse(data);
        }

        [HttpGet("{id:guid}")]
		public IActionResult Get(Guid id)
		{
			var data = _casoQueries.Get(id);

			return CustomResponse(data);
		}

		[HttpPost]
		public IActionResult Add([FromBody] AddCasoViewModel viewModel)
		{
			if (!ModelState.IsValid) return CustomResponse(ModelState);

			var data = _casoService.Add(viewModel);

			return CustomResponse(data);
		}

		[HttpPut]
		public IActionResult Update(UpdateCasoViewModel viewModel)
		{
			if (!ModelState.IsValid) return CustomResponse(ModelState);

			var data = _casoService.Update(viewModel);

			return CustomResponse(data);
		}

		[HttpGet("buscar-vara")]
		public IActionResult BuscarVara([FromQuery] string termo)
		{
			var data = _casoQueries.BuscarVara(termo);

			return CustomResponse(data);
		}

		[HttpGet("buscar-foro")]
		public IActionResult BuscarForo([FromQuery] string termo)
		{
			var data = _casoQueries.BuscarForo(termo);

			return CustomResponse(data);
		}

		[HttpGet("buscar-acao")]
		public IActionResult BuscarAcao([FromQuery] string termo)
		{
			var data = _casoQueries.BuscarAcao(termo);

			return CustomResponse(data);
		}

		[HttpGet("buscar-pasta")]
		public IActionResult BuscarPasta([FromQuery] string termo)
		{
			var data = _casoQueries.BuscarPasta(termo);

			return CustomResponse(data);
		}

		[HttpGet("buscar-qualificacao")]
		public IActionResult BuscarQualificacao([FromQuery] string termo)
		{
			var data = _casoQueries.BuscarQualificacao(termo);

			return CustomResponse(data);
		}

		[HttpGet("buscar-caso")]
		public IActionResult BuscarCaso([FromQuery] string termo)
		{
			var data = _casoQueries.BuscarCaso(termo);

			return CustomResponse(data);
		}
	}
}
