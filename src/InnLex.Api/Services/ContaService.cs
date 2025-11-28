using InnLex.Api.Configs;
using InnLex.Api.Dtos.Usuarios;
using InnLex.Api.Notification;
using InnLex.Api.ViewModels.Usuarios;
using InnLex.Data;
using InnLex.Domain.Identity;
using InnLex.Domain.Identity.Permissions;
using InnLex.Domain.Models.Pessoas;
using InnLex.Emails;
using InnLex.Emails.ViewModels;
using InnLex.Shared.StringResources;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InnLex.Api.Services
{
	public interface IContaService
    {
        void AlterarSenha(AlterarSenhaViewModel viewModel);
        void AlterarSituacao(AlterarStatusViewModel viewModel);
        void Atualizar(PerfilViewModel viewModel);
        void AtualizarPerfil(PerfilViewModel viewModel);
        DadosUsuarioDto? Autenticar(UsuarioLoginViewModel viewModel);
        void CriarUsuario(UsuarioRegistroViewModel viewModel);
        void Logout();
        void ObterRefreshToken(Guid refreshToken);
        void PermissoesUsuarioAtualizar(PermissionUpdate[] permissions);
        void RecuperarSenha(RecuperarSenhaViewModel viewModel, HttpRequest httpRequest);
        void RedefinirSenha(RedefinirSenhaViewModel viewModel);
        void RevogarToken(string email);
    }

    public class ContaService : BaseService, IContaService
    {
        private readonly ILogger<ContaService> _logger;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppSettings _appSettings;
        private readonly ISendEmail _sendEmail;
        private readonly IAspNetUser _user;

        public ContaService(
            ILogger<ContaService> logger,
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IOptions<AppSettings> appSettings,
            ISendEmail sendEmail,
            IAspNetUser user,
            ApplicationDbContext context,
            INotificator notificator) : base(context, notificator)
        {
            _logger = logger;
            _signInManager = signInManager;
            _userManager = userManager;
            _appSettings = appSettings.Value;
            _sendEmail = sendEmail;
            _user = user;
        }

        public void CriarUsuario(UsuarioRegistroViewModel viewModel)
        {
            var pessoa = new Pessoa(TipoPessoa.Fisica, viewModel.Name, viewModel.Name, TipoPerfil.Usuario);

            var usuario = new ApplicationUser
            {
                UserName = viewModel.Email,
                Name = viewModel.Name,
                Pessoa = pessoa,
                Email = viewModel.Email,
                EmailConfirmed = true,
            };

            var resultado = _userManager.CreateAsync(usuario, viewModel.Senha).Result;

            if (!resultado.Succeeded)
                foreach (var error in resultado.Errors)
                    Notify(error.Description);
            else
            {
                var permissions = PermissionDisplay.GetPermissions();
                var claims = permissions.Select(x => new Claim(CustomClaimTypes.Permission, x.Value));
                var claimsRegister = _userManager.AddClaimsAsync(usuario, claims).Result;

                if (claimsRegister.Succeeded)
                    return;

                foreach (var error in claimsRegister.Errors)
                    Notify(error.Description);
            }
        }

        public DadosUsuarioDto? Autenticar(UsuarioLoginViewModel viewModel)
        {
            var resultado = _signInManager.PasswordSignInAsync(viewModel.Email, viewModel.Senha, false, true).Result;

            if (resultado.Succeeded)
                return GerarJwt(viewModel.Email);

            if (resultado.IsLockedOut)
            {
                Notify("Usuário temporariamente bloqueado por tentativas inválidas");
                return null;
            }

            Notify("Usuário ou Senha incorretos");

            return null;
        }

        public void RecuperarSenha(RecuperarSenhaViewModel viewModel, HttpRequest httpRequest)
        {
            var usuario = _userManager.FindByEmailAsync(viewModel.Email).Result;

            if (usuario != null)
            {
                var recuperar = _userManager.GeneratePasswordResetTokenAsync(usuario).Result;

                if (recuperar != null)
                {
                    var url = EmailUrl.BuildUrl(httpRequest, "/conta/redefinir-senha/", new string[] { recuperar, usuario.Email });

                    _sendEmail.WithTo(usuario.Email).WithEmailRedefinirSenha(new EmailRedefinirSenhaViewModel("Redefinição de Senha", url));

                    if (!_sendEmail.Send())
                        Notify(_sendEmail.Error());

                    return;
                }

                Notify("Não foi possível realizar a recuperação da senha.");

                return;
            }

            Notify("E-mail não cadastrado.");
        }

        public void RedefinirSenha(RedefinirSenhaViewModel viewModel)
        {
            var usuario = _userManager.FindByEmailAsync(viewModel.Email).Result;

            if (usuario == null)
            {
                Notify("Não foi possível redefinir a senha!");
                return;
            }

            var redfinir = _userManager.ResetPasswordAsync(usuario, viewModel.Code, viewModel.Password).Result;

            if (!redfinir.Succeeded)
                Notify("Não foi possível redefinir a senha!");
        }

        public void AlterarSenha(AlterarSenhaViewModel viewModel)
        {
            var usuario = _userManager.FindByIdAsync(_user.ObterUserId().ToString()).Result;

            if (usuario == null)
            {
                Notify("Não foi possível alterar a senha!");
                return;
            }

            var alterar = _userManager.ChangePasswordAsync(usuario, viewModel.OldPassword, viewModel.NewPassword).Result;

            if (!alterar.Succeeded)
                foreach (var error in alterar.Errors)
                    Notify(error.Description);
        }

        public void AtualizarPerfil(PerfilViewModel viewModel)
        {
            var usuario = _context.ApplicationUser.Include(x => x.Pessoa).FirstOrDefault(x => x.Id == viewModel.Id);

            if (usuario == null)
            {
                Notify("Não foi possível atualizar os dados do perfil!");
                return;
            }

            if (usuario.Email != viewModel.Email)
            {
                var existingUser = _userManager.FindByEmailAsync(viewModel.Email).Result;

                if (existingUser != null)
                {
                    Notify("E-mail informado já esta em uso!");
                    return;
                }
            }

            usuario.UserName = viewModel.Email;
            usuario.Email = viewModel.Email;
            usuario.Name = viewModel.Name;

            usuario.Pessoa.UpdateData(usuario.Pessoa.TipoPessoa, viewModel.Name, viewModel.Name, usuario.Pessoa.Perfil);
            _context.Pessoa.Update(usuario.Pessoa);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            var resultado = _userManager.UpdateAsync(usuario).Result;

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    Notify(error.Description);
                }
            }
        }

        public void Atualizar(PerfilViewModel viewModel)
        {
            var usuario = _context.ApplicationUser.Include(x => x.Pessoa).FirstOrDefault(x => x.Id == viewModel.Id);

            if (usuario == null)
            {
                Notify("Usuário inexistente!");
                return;
            }

            if (_user.ObterUserId() == viewModel.Id && !viewModel.Ativo)
            {
                Notify("Alteração de situação do próprio usuário não é permitida!");
                return;
            }

            usuario.Name = viewModel.Name;
            usuario.Email = viewModel.Email;
            usuario.UserName = viewModel.Email;

            usuario.Pessoa.UpdateData(usuario.Pessoa.TipoPessoa, viewModel.Name, viewModel.Name, usuario.Pessoa.Perfil);
            _context.Pessoa.Update(usuario.Pessoa);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            var update = _userManager.UpdateAsync(usuario).Result;

            if (!update.Succeeded)
            {
                foreach (var e in update.Errors)
                {
                    Notify(e.Description);
                }

                return;
            }
        }

        public void AlterarSituacao(AlterarStatusViewModel viewModel)
        {
            if (_user.ObterUserId() == viewModel.Id)
            {
                Notify("Alteração de situação do próprio usuário não é permitida!");
                return;
            }

            var usuario = _context.ApplicationUser.Include(x => x.Pessoa).FirstOrDefault(x => x.Id == viewModel.Id);

            if (usuario == null)
            {
                Notify("Usuário inexistente!");
                return;
            }

            usuario.Pessoa.AlterarStatus();
            _context.Pessoa.Update(usuario.Pessoa);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            var resultado = _userManager.UpdateAsync(usuario).Result;

            if (!resultado.Succeeded)
            {
                foreach (var e in resultado.Errors)
                {
                    Notify(e.Description);
                }
            }
        }

        public void PermissoesUsuarioAtualizar(PermissionUpdate[] permissions)
        {
            var userId = permissions?.FirstOrDefault()?.UserId ?? Guid.Empty;

            var mesmoUsuario = _user.ObterUserId() == userId;

            var usuario = _context.ApplicationUser.Include(x => x.Pessoa).FirstOrDefault(x => x.Id == userId);

            if (usuario == null)
            {
                Notify("Não foi possível obter os dados do usuário!");
                return;
            }

            List<Claim> claims = _userManager.GetClaimsAsync(usuario).Result.ToList();
            var claimsRemove = _userManager.RemoveClaimsAsync(usuario, claims).Result;

            if (!claimsRemove.Succeeded)
            {
                foreach (var e in claimsRemove.Errors)
                    Notify(e.Description);

                return;
            }

            claims = new List<Claim>();

            foreach (var p in permissions ?? Array.Empty<PermissionUpdate>())
            {
                var add = p.Permissions.Where(x => x.Selected).Select(x => new Claim(CustomClaimTypes.Permission, x.Permission.Value)).ToList();
                claims.AddRange(add);
            }

            if (mesmoUsuario && claims.All(x => x.Value != Permissions.UsuariosEditar))
            {
                claims.Add(new Claim(CustomClaimTypes.Permission, Permissions.UsuariosEditar));
            }

            claims.Add(new Claim(CustomClaimTypes.Permission, Permissions.Geral));
            var claimsRegister = _userManager.AddClaimsAsync(usuario, claims).Result;

            if (!claimsRegister.Succeeded)
            {
                foreach (var e in claimsRegister.Errors)
                    Notify(e.Description);

                return;
            }

            usuario.Pessoa.UpdateData(
                usuario.Pessoa.TipoPessoa,
                usuario.Pessoa.RazaoSocial,
                usuario.Pessoa.NomeFantasia,
                usuario.Pessoa.Perfil);

            _context.Pessoa.Update(usuario.Pessoa);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);
        }

        public void Logout() => _signInManager.SignOutAsync().Wait();

        public void ObterRefreshToken(Guid refreshToken)
        {
            var token = _context.RefreshTokens.FirstOrDefaultAsync(u => u.Token == refreshToken).Result;

            token = token != null && token.ExpirationDate.ToLocalTime() > DateTime.Now ? token : null;

            if (token is null)
            {
                Notify("Refresh Token expirado");
                return;
            }

            GerarJwt(token.Username);
        }

        private DadosUsuarioDto? GerarJwt(string email)
        {
            try
            {
                var user = _userManager.FindByEmailAsync(email).Result;
                var claims = _userManager.GetClaimsAsync(user).Result;

                var identityClaims = ObterClaimsUsuario(claims, user).Result;
                var encodedToken = CodificarToken(identityClaims);

                GerarRefreshToken(email);

                return DadosUsuarioDto.FromModel(user, encodedToken);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar JWT");

                return null;
            }
        }

        private async Task<ClaimsIdentity> ObterClaimsUsuario(ICollection<Claim> claims, ApplicationUser user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Nbf, ToUnixEpochDate(DateTime.UtcNow).ToString()));
            claims.Add(new Claim(JwtRegisteredClaimNames.Iat, ToUnixEpochDate(DateTime.UtcNow).ToString(), ClaimValueTypes.Integer64));
            foreach (var userRole in userRoles)
                claims.Add(new Claim("role", userRole));

            var identityClaims = new ClaimsIdentity();
            identityClaims.AddClaims(claims);

            return identityClaims;
        }

        private string CodificarToken(ClaimsIdentity identityClaims)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);

            var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = _appSettings.Emissor,
                Audience = _appSettings.ValidoEm,
                Subject = identityClaims,
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha384Signature)
            });

            return tokenHandler.WriteToken(token);
        }

        private static long ToUnixEpochDate(DateTime date) => (long)Math.Round((date.ToUniversalTime() - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero)).TotalSeconds);

        private void GerarRefreshToken(string email)
        {
            var refreshToken = new RefreshToken
            {
                Username = email,
                ExpirationDate = DateTime.UtcNow.AddMinutes(_appSettings.RefreshTokenExpiracaoMinutos),
                Token = Guid.NewGuid()
            };

            _context.RefreshTokens.RemoveRange(_context.RefreshTokens.Where(u => u.Username == email));
            
            _context.RefreshTokens.Add(refreshToken);

            _context.SaveChanges();

            _user.ObterHttpContext()?.Response.Cookies.Append("X-Refresh-Token", refreshToken.Token.ToString(),
                new CookieOptions
                {
                    Expires = refreshToken.ExpirationDate,
                    HttpOnly = true,
                    Secure = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.None
                });
        }

        public void RevogarToken(string email)
        {
            _context.RefreshTokens.RemoveRange(_context.RefreshTokens.Where(u => u.Username == email));

            _context.SaveChanges();
        }
    }
}
