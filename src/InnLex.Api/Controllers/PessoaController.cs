using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Api.Services;
using InnLex.Api.ViewModels.Pessoas;
using InnLex.Data.Query.Models;
using InnLex.Domain.Identity;
using InnLex.Domain.Models.Pessoas;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
	public class PessoaController : MainController
    {
        private readonly IPessoaQueries _pessoaQueries;
        private readonly IPessoaService _pessoaService;

        public PessoaController(IPessoaQueries pessoaQueries,
                                IPessoaService pessoaService,
                                INotificator notificador,
                                IAspNetUser user) : base(notificador, user)
        {
            _pessoaQueries = pessoaQueries;
            _pessoaService = pessoaService;
        }

        [HttpPost("list")]
        public IActionResult List(TableFilterModel args)
        {
            var data = _pessoaQueries.GetList(args);

            return CustomResponse(data);
        }

        [HttpGet("{id:guid}")]
        public IActionResult Get(Guid id)
        {
            var data = _pessoaQueries.Get(id);

            return CustomResponse(data);
        }

        [HttpGet("notas/{pessoaId:guid}")]
        public IActionResult GetNotas(Guid pessoaId)
        {
            var data = _pessoaQueries.GetNotas(pessoaId);

            return CustomResponse(data);
        }

        [HttpPost]
        public IActionResult Add([FromBody] AddPessoaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _pessoaService.Add(viewModel);

            return CustomResponse(data);
        }

        [HttpPut]
        public IActionResult Update(UpdatePessoaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var data = _pessoaService.Update(viewModel);

            return CustomResponse(data);
        }

		[HttpGet("buscar-pessoa")]
		public IActionResult BuscarPessoa([FromQuery] string razaoSocial, [FromQuery] List<TipoPerfil> perfis)
		{
			var data = _pessoaQueries.BuscarPessoa(razaoSocial, perfis?.ToArray());

			return CustomResponse(data);
		}

		[HttpDelete("{id:guid}")]
		public IActionResult Delete(Guid id)
		{
			var data = _pessoaService.Delete(id);

			return CustomResponse(data);
		}
	}
}
