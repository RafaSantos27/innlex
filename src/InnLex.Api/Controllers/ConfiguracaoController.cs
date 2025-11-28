using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Api.Services;
using InnLex.Api.ViewModels.Configuracoes;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
	public class ConfiguracaoController : MainController
    {
        private readonly IConfiguracaoQueries _configuracaoQueries;
        private readonly IConfiguracaoService _configuracaoService;

        public ConfiguracaoController(IConfiguracaoQueries configuracaoQueries,
                                      IConfiguracaoService configuracaoService,
                                      INotificator notificador,
                                      IAspNetUser user) : base(notificador, user)
        {
            _configuracaoQueries = configuracaoQueries;
            _configuracaoService = configuracaoService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return CustomResponse(_configuracaoQueries.Get());
        }

        [HttpPost]
        public IActionResult Update(UpdateConfiguracaoViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _configuracaoService.Update(viewModel);

            return CustomResponse();
        }
    }
}
