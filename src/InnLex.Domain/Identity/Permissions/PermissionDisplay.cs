using System.Reflection;

namespace InnLex.Domain.Identity.Permissions
{
	public class PermissionDisplay
	{
		public PermissionDisplay(string value, string groupName, string name, string description)
		{
			Value = value;
			GroupName = groupName;
			Name = name ?? throw new ArgumentNullException(nameof(name));
			Description = description ?? throw new ArgumentNullException(nameof(description));
		}

		public string Value { get; private set; }

		public string GroupName { get; private set; }

		public string Name { get; private set; }

		public string Description { get; private set; }

		public static List<PermissionDisplay> GetPermissions()
		{
			var result = new List<PermissionDisplay>();
			Type type = typeof(Permissions);
			FieldInfo[] fields = type.GetFields(BindingFlags.Static | BindingFlags.Public);

			foreach (FieldInfo fi in fields)
			{
				if (fi != null)
				{
					string value = fi!.GetValue(null)!.ToString()!;
					var member = type.GetMember(fi.Name);
					var name = member[0].GetCustomAttributesData()[0].NamedArguments[0].TypedValue.Value!.ToString();
					var description = member[0].GetCustomAttributesData()[0].NamedArguments[1].TypedValue.Value!.ToString();
					var groupName = member[0].GetCustomAttributesData()[0].NamedArguments[2].TypedValue.Value!.ToString();

					result.Add(new PermissionDisplay(
						value,
						groupName!,
						name!,
						description!));
				}
			}

			return result;
		}
	}
}
