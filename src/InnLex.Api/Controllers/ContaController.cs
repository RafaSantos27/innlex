using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Api.Services;
using InnLex.Api.ViewModels.Usuarios;
using InnLex.Data.Query.Models;
using InnLex.Domain.Identity;
using InnLex.Domain.Identity.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers
{
	public class ContaController : MainController
    {
        private readonly IContaService _contaService;
        private readonly IContaQueries _contaQueries;

        public ContaController(
           IContaService contaService,
           IContaQueries contaQueries,
           INotificator notificator,
           IAspNetUser user) : base(notificator, user)
        {
            _contaService = contaService;
            _contaQueries = contaQueries;
        }

        [HttpPost("nova-conta")]
        [Authorize(Permissions.UsuariosAdicionar)]
        public IActionResult Registrar(UsuarioRegistroViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.CriarUsuario(viewModel);

            return CustomResponse();
        }

        [HttpPost("autenticar")]
        [AllowAnonymous]
        public IActionResult Login(UsuarioLoginViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            return CustomResponse(_contaService.Autenticar(viewModel));
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public IActionResult RefreshToken()
        {
            
            var refreshToken = Request.Cookies["X-Refresh-Token"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                NotifyError("Refresh Token inválido");
                return Unauthorized();
            }

            _contaService.ObterRefreshToken(Guid.Parse(refreshToken));

            return CustomResponse();
        }

        [HttpPost("check-auth")]
        [AllowAnonymous]
        public IActionResult CheckAuth()
        {
            var accessToken = Request.Cookies["X-Access-Token"];

            return CustomResponse(!string.IsNullOrEmpty(accessToken));
        }

        [HttpDelete("revogar-token")]
        public IActionResult RevogarToken(string email)
        {
            _contaService.RevogarToken(email);

            return CustomResponse();
        }

        [HttpPost("recuperar-senha")]
        [AllowAnonymous]
        public IActionResult RecuperarSenha([FromBody] RecuperarSenhaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.RecuperarSenha(viewModel, Request);

            return CustomResponse();
        }

        [HttpPost("redefinir-senha")]
        [AllowAnonymous]
        public IActionResult RedefinirSenha([FromBody] RedefinirSenhaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.RedefinirSenha(viewModel);

            return CustomResponse();
        }

        [HttpPost("usuarios")]
        [Authorize(Permissions.UsuariosListar)]
        public IActionResult List([FromBody] TableFilterModel args)
        {
            var data = _contaQueries.GetList(args);

            return CustomResponse(data);
        }

        [HttpPost("alterar-senha")]
        public IActionResult AlterarSenha([FromBody] AlterarSenhaViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.AlterarSenha(viewModel);

            return CustomResponse();
        }

        [HttpGet("perfil")]
        public async Task<IActionResult> Perfil()
        {
            var perfil = await _contaQueries.Perfil();

            if (perfil == null)
            {
                NotifyError("Não foi possível obter os dados do perfil!");
                return CustomResponse();
            }

            return CustomResponse(perfil);
        }

        [HttpGet("perfil-por-id/{id}")]
        public async Task<IActionResult> PerfilPorId(string id)
        {
            var perfil = await _contaQueries.PerfilPorId(id);

            if (perfil == null)
            {
                NotifyError("Não foi possível obter os dados do perfil!");
                return CustomResponse();
            }

            return CustomResponse(perfil);
        }

        [HttpPost("perfil")]
        public IActionResult AtualizarPerfil([FromBody] PerfilViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.AtualizarPerfil(viewModel);

            return CustomResponse();
        }

        [HttpGet("usuario")]
        public async Task<IActionResult> Usuario(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                NotifyError("Usuário inexistente!");
                return CustomResponse();
            }

            return CustomResponse(await _contaQueries.Usuario(id));
        }

        [HttpPost("atualizar")]
        [Authorize(Permissions.UsuariosEditar)]
        public IActionResult Atualizar(PerfilViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.Atualizar(viewModel);

            return CustomResponse();
        }

        [HttpPost("alterar-situacao")]
        [Authorize(Permissions.UsuariosEditar)]
        public IActionResult AlterarSituacao([FromBody] AlterarStatusViewModel viewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            _contaService.AlterarSituacao(viewModel);

            return CustomResponse();
        }

        [HttpPost("verifica-permissao")]
        public IActionResult VerificaPermissao([FromBody] VerificaPermissaoViewModel viewModel)
        {
            if (!_user.PossuiPermissao(viewModel.Permissoes))
                NotifyError("Usuário não autorizado!");

            return CustomResponse();
        }

        [HttpGet("permissoes-usuario/{id}")]
        public IActionResult PermissoesUsuario(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                NotifyError("Usuário inexistente!");
                return CustomResponse();
            }

            var permissoes = _contaQueries.PermissoesUsuario(id);

            if (permissoes == null)
            {
                NotifyError("Não foi possível obter os dados do usuário!");
                return CustomResponse();
            }

            return CustomResponse(permissoes);
        }

        [HttpPost("permissoes-usuario")]
        [Authorize(Permissions.UsuariosEditar)]
        public IActionResult PermissoesUsuarioAtualizar([FromBody] PermissionUpdate[] permissions)
        {
            _contaService.PermissoesUsuarioAtualizar(permissions);

            return CustomResponse();
        }

        [HttpGet("permissoes")]
        public IActionResult Permissoes()
        {
            var permissions = PermissionDisplay.GetPermissions();

            return CustomResponse(permissions);
        }

        [HttpPost("sair")]
        [AllowAnonymous]
        public IActionResult Logout()
        {
            _contaService.Logout();

            return CustomResponse();
        }

        [HttpGet("responsaveis")]
        public IActionResult Responsaveis() => CustomResponse(_contaQueries.Responsaveis());
    }
}
