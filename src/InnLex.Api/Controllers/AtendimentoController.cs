using InnLex.Api.Dtos.Atendimentos;
using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Api.Services;
using InnLex.Api.ViewModels.Atendimentos;
using InnLex.Data.Query.Models;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
    public class AtendimentoController : MainController
    {
        private readonly IAtendimentoQueries _atendimentoQueries;
        private readonly IAtendimentoService _atendimentoService;

        public AtendimentoController(IAtendimentoQueries atendimentoQueries,
                                     IAtendimentoService atendimentoService,
                                     INotificator notificador,
                                     IAspNetUser user) : base(notificador, user)
        {
            _atendimentoQueries = atendimentoQueries;
            _atendimentoService = atendimentoService;
        }

        [HttpPost("list")]
        public IActionResult List(TableFilterModel args)
        {
            var data = _atendimentoQueries.GetList(args);

            return CustomResponse(data);
        }

        [HttpPost("list/{id:guid}")]
        public IActionResult ListPorPessoa(Guid id, [FromBody]TableFilterModel args)
        {
            var data = _atendimentoQueries.GetListPorPessoa(id, args);

            return CustomResponse(data);
        }

        [HttpGet("{id:guid}")]
        public IActionResult Get(Guid id)
        {
            var data = _atendimentoQueries.Get(id);

            return CustomResponse(data);
        }

        [HttpGet("anotacoes/{id:guid}")]
        public IActionResult GetAnotacoes(Guid id)
        {
            var data = _atendimentoQueries.GetAnotacoes(id);

            return CustomResponse(data);
        }

        [HttpGet("primeira-anotacao/{id:guid}")]
        public IActionResult GetPrimeiraAnotacao(Guid id)
        {
            var data = _atendimentoQueries.GetPrimeiraAnotacao(id);

            return CustomResponse(data);
        }

        [HttpPost]
        public IActionResult Add([FromBody] AddAtendimentoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _atendimentoService.Add(viewModel);

            return CustomResponse(data);
        }

        [HttpPut]
        public IActionResult Update(UpdateAtendimentoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _atendimentoService.Update(viewModel);

            return CustomResponse(data);
        }

		[HttpGet("buscar-cliente")]
		public IActionResult BuscarCliente([FromQuery] string nome)
		{
			var data = _atendimentoQueries.BuscarCliente(nome);

			return CustomResponse(data);
		}

		[HttpPost("adicionar-anotacao")]
		public IActionResult AdicionarAnotacao(Guid id, string anotacao, bool privado)
		{
			var data = _atendimentoService.AddAnotacao(id, anotacao, privado);

			AnotacaoDto? register = null;

			if (data != null)
				register = _atendimentoQueries.GetAnotacao((Guid)data);

			return CustomResponse(register);
		}

        [HttpPost("atualizar-anotacao")]
        public IActionResult AtualizarAnotacao(Guid id, string anotacao, bool privado)
        {
            var data = _atendimentoService.UpdateAnotacao(id, anotacao, privado);

            AnotacaoDto? register = null;

            if (data != null)
                register = _atendimentoQueries.GetAnotacao((Guid)data);

            return CustomResponse(register);
        }

        [HttpPost("encerrar")]
        public IActionResult Encerrar(Guid id)
        {
            var data = _atendimentoService.Encerrar(id);

                AtendimentoDto? register = null;

            if (data != null)
                register = _atendimentoQueries.Get((Guid)data);

            return CustomResponse(register);
        }

        [HttpPost("reabrir")]
        public IActionResult Reabrir(Guid id)
        {
            var data = _atendimentoService.Reabrir(id);

            AtendimentoDto? register = null;

            if (data != null)
                register = _atendimentoQueries.Get((Guid)data);

            return CustomResponse(register);
        }
    }
}
