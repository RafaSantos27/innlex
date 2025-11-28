namespace InnLex.Domain.Identity.Permissions
{
	public class PermissionUpdateCheck
	{
		public bool Selected { get; set; }

		public PermissionDisplay Permission { get; set; } = null!;
	}
}
