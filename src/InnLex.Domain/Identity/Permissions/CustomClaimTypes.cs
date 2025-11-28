using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace InnLex.Domain.Identity.Permissions
{
	public class CustomClaimTypes
	{
		public const string Permission = "permission";
	}

	public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
	{
		readonly UserManager<ApplicationUser> _userManager;

		public PermissionAuthorizationHandler(UserManager<ApplicationUser> userManager) => _userManager = userManager;

		protected override async Task HandleRequirementAsync(
			AuthorizationHandlerContext context,
			PermissionRequirement requirement)
		{
			var user = await _userManager.GetUserAsync(context.User);

			List<Claim> claims = new();

			if (user != null)
				claims = _userManager.GetClaimsAsync(user).Result.ToList();

			var permissions = claims?.Where(x =>
				x.Type == CustomClaimTypes.Permission &&
				x.Value == requirement.Permission &&
				x.Issuer == "LOCAL AUTHORITY"
			).Select(x => x.Value);

			if (permissions is not null && permissions.Any())
			{
				context.Succeed(requirement);
				return;
			}
		}
	}
}
