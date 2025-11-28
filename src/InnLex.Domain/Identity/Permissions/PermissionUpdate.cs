namespace InnLex.Domain.Identity.Permissions
{
	public class PermissionUpdate
	{
		public Guid UserId { get; set; }

		public string GroupName { get; set; } = string.Empty;

		public bool Selected { get; set; }

		public PermissionUpdateCheck[] Permissions { get; set; } = null!;
	}
}
