using InnLex.Domain.Models.Configuracoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public class ConfiguracaoMapping : EntityMapping<Configuracao>
    {
        public override void Configure(EntityTypeBuilder<Configuracao> builder)
        {
            base.Configure(builder);

            builder.Property(p => p.SmtpServidor).HasColumnType("varchar(150)");
            builder.Property(p => p.SmtpPorta);
            builder.Property(p => p.SmtpUsuario).HasColumnType("varchar(150)");
            builder.Property(p => p.SmtpSenha).HasColumnType("varchar(50)");
            builder.Property(p => p.SmtpSsl);
            builder.Property(p => p.FromNome).HasColumnType("varchar(150)");
            builder.Property(p => p.FromEmail).HasColumnType("varchar(150)");
            builder.Property(p => p.Logo).HasColumnType("varchar(250)");
            builder.Property(p => p.NomeEmpresa).HasColumnType("varchar(150)");
            builder.Property(p => p.RazaoSocial).HasColumnType("varchar(150)");
            builder.Property(p => p.Cnpj).HasColumnType("varchar(20)");
            builder.Property(p => p.Endereco).HasColumnType("varchar(150)");
            builder.Property(p => p.Telefone).HasColumnType("varchar(20)");
            builder.Property(p => p.Email).HasColumnType("varchar(150)");
            builder.Property(p => p.Site).HasColumnType("varchar(150)");
            builder.Property(p => p.Whatsapp).HasColumnType("varchar(20)");
        }
    }
}
