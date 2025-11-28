using InnLex.Domain.Models.Pessoas;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnLex.Domain.Identity
{
	public class ApplicationUser : IdentityUser<Guid>
	{
        [Column(TypeName = "varchar(250)")]
		public string Name { get; set; } = string.Empty;
		public Pessoa Pessoa { get; set; }
    }
}
