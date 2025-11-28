using InnLex.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
	public class ApplicationUserMapping : IEntityTypeConfiguration<ApplicationUser>
	{
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasOne(x => x.Pessoa)
                   .WithOne(x => x.Usuario)
                   .HasForeignKey<ApplicationUser>("PessoaId")
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
