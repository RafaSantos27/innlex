using InnLex.Domain.Identity.Permissions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace InnLex.Domain.Identity
{
	public interface IAspNetUser
	{
		string Name { get; }

		Guid ObterUserId();

		string ObterUserEmail();

		bool EstaAutenticado();

		bool PossuiRole(string role);

		IEnumerable<Claim> ObterClaims();

		HttpContext? ObterHttpContext();

		bool PossuiPermissao(List<string> permissoes);
	}
	public class AspNetUser : IAspNetUser
	{
		private readonly IHttpContextAccessor _accessor;

		public AspNetUser(IHttpContextAccessor accessor) => _accessor = accessor;

		public string Name => _accessor?.HttpContext?.User?.Identity?.Name ?? "";

		public Guid ObterUserId() => EstaAutenticado() ? Guid.Parse(_accessor?.HttpContext?.User.GetUserId() ?? "") : Guid.Empty;

		public string ObterUserEmail() => EstaAutenticado() ? _accessor?.HttpContext?.User.GetUserEmail() ?? "" : "";

		public bool EstaAutenticado() => _accessor?.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

		public bool PossuiRole(string role) => _accessor?.HttpContext?.User.IsInRole(role) ?? false;

		public IEnumerable<Claim> ObterClaims() => _accessor?.HttpContext?.User?.Claims ?? new List<Claim>();

		public HttpContext? ObterHttpContext() => _accessor?.HttpContext;

		public bool PossuiPermissao(List<string> permissoes)
		{
			var claims = ObterClaims();

			return claims?.Any(x =>
				x.Type == CustomClaimTypes.Permission &&
				x.Issuer == "LOCAL AUTHORITY" &&
				permissoes.Any(y => y == x.Value)
			) ?? false;
		}
	}
	public static class ClaimsPrincipalExtensions
	{
		public static string? GetUserId(this ClaimsPrincipal principal)
		{
			if (principal == null)
				throw new ArgumentException(null, nameof(principal));

			var claim = principal.FindFirst(ClaimTypes.NameIdentifier);

			return claim?.Value;
		}

		public static string? GetUserEmail(this ClaimsPrincipal principal)
		{
			if (principal == null)
				throw new ArgumentException(null, nameof(principal));

			var claim = principal.FindFirst("email");

			return claim?.Value;
		}
	}
}
