using InnLex.Domain.Models.Pessoas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InnLex.Data.Configs
{
    public class PessoaMapping : EntityMapping<Pessoa>
    {
        public override void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TipoPessoa).IsRequired().HasColumnType("int");

            builder.Property(x => x.RazaoSocial).IsRequired().HasColumnType("varchar(100)");

            builder.Property(x => x.NomeFantasia).HasColumnType("varchar(100)");

            builder.Property(x => x.Perfil).IsRequired().HasColumnType("int");

            builder.HasMany(x => x.Telefones).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Emails).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Sites).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Enderecos).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Complemento).WithOne(x => x.Pessoa).HasForeignKey<Complemento>("PessoaId").OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Documentacao).WithOne(x => x.Pessoa).HasForeignKey<Documentacao>("PessoaId").OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Credenciais).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Casos).WithOne(x => x.Responsavel).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoClientes).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoEnvolvidos).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.CasoAcessoEnvolvidos).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.EquipePessoas).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Atendimentos).WithOne(x => x.Responsavel).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Tarefas).WithOne(x => x.Responsavel).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Prazos).WithOne(x => x.Responsavel).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Anotacoes).WithOne(x => x.Responsavel).OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.Notas).WithOne(x => x.Pessoa).OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class TelefoneMapping : EntityMapping<Telefone>
    {
        public override void Configure(EntityTypeBuilder<Telefone> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TipoTelefone).HasColumnType("int");

            builder.Property(x => x.Numero).HasColumnType("varchar(11)");

            builder.Property(x => x.Operadora).HasColumnType("varchar(20)");
        }
    }

    public class EmailMapping : EntityMapping<Email>
    {
        public override void Configure(EntityTypeBuilder<Email> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TipoEmail).HasColumnType("int");

            builder.Property(x => x.Valor).HasColumnType("varchar(150)");
        }
    }

    public class SiteMapping : EntityMapping<Site>
    {
        public override void Configure(EntityTypeBuilder<Site> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Valor).HasColumnType("varchar(150)");
        }
    }

    public class EnderecoMapping : EntityMapping<Endereco>
    {
        public override void Configure(EntityTypeBuilder<Endereco> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TipoEndereco).HasColumnType("int");

            builder.Property(x => x.Cep).HasColumnType("varchar(8)");

            builder.Property(x => x.Logradouro).HasColumnType("varchar(150)");

            builder.Property(x => x.Numero).HasColumnType("varchar(10)");

            builder.Property(x => x.Complemento).HasColumnType("varchar(20)");

            builder.Property(x => x.Bairro).HasColumnType("varchar(100)");

            builder.Property(x => x.Cidade).HasColumnType("varchar(100)");

            builder.Property(x => x.Uf).HasColumnType("varchar(2)");
        }
    }

    public class ComplementoMapping : EntityMapping<Complemento>
    {
        public override void Configure(EntityTypeBuilder<Complemento> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Nascimento).HasColumnType("date");

            builder.Property(x => x.Empresa).HasColumnType("varchar(100)");

            builder.Property(x => x.Profissao).HasColumnType("varchar(100)");

            builder.Property(x => x.AtividadeEconomica).HasColumnType("varchar(20)");

            builder.Property(x => x.EstadoCivil).HasColumnType("varchar(20)");

            builder.Property(x => x.Codigo).HasColumnType("varchar(20)");

            builder.Property(x => x.NomePai).HasColumnType("varchar(100)");

            builder.Property(x => x.NomeMae).HasColumnType("varchar(100)");

            builder.Property(x => x.Naturalidade).HasColumnType("varchar(100)");

            builder.Property(x => x.Nacionalidade).HasColumnType("varchar(100)");

            builder.Property(x => x.Comentarios).HasColumnType("nvarchar(max)");

            builder.HasOne(x => x.ContaBancaria)
                   .WithOne(x => x.Complemento)
                   .HasForeignKey<ContaBancaria>("ComplementoId")
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }

    public class ContaBancariaMapping : EntityMapping<ContaBancaria>
    {
        public override void Configure(EntityTypeBuilder<ContaBancaria> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.TipoContaBancaria).HasColumnType("int");

            builder.Property(x => x.Banco).HasColumnType("varchar(100)");

            builder.Property(x => x.Agencia).HasColumnType("varchar(10)");

            builder.Property(x => x.Conta).HasColumnType("varchar(20)");

            builder.Property(x => x.Pix).HasColumnType("varchar(50)");
        }
    }

    public class DocumentacaoMapping : EntityMapping<Documentacao>
    {
        public override void Configure(EntityTypeBuilder<Documentacao> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.InscricaoFederal).HasColumnType("varchar(14)");

            builder.Property(x => x.InscricaoEstadual).HasColumnType("varchar(20)");

            builder.Property(x => x.InscricaoMunicipal).HasColumnType("varchar(20)");

            builder.Property(x => x.OptanteSimples).HasColumnType("bit");

            builder.Property(x => x.Rg).HasColumnType("varchar(20)");

            builder.Property(x => x.Ctps).HasColumnType("varchar(40)");

            builder.Property(x => x.Pis).HasColumnType("varchar(20)");

            builder.Property(x => x.TituloEleitor).HasColumnType("varchar(20)");

            builder.Property(x => x.Cnh).HasColumnType("varchar(20)");

            builder.Property(x => x.Passaporte).HasColumnType("varchar(20)");

            builder.Property(x => x.CertidaoReservista).HasColumnType("varchar(20)");
        }
    }

    public class CredencialMapping : EntityMapping<Credencial>
    {
        public override void Configure(EntityTypeBuilder<Credencial> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Descricao).HasColumnType("varchar(30)");

            builder.Property(x => x.Usuario).HasColumnType("varchar(150)");

            builder.Property(x => x.Senha).HasColumnType("varchar(500)");

            builder.Property(x => x.Comentarios).HasColumnType("varchar(250)");
        }
    }

    public class NotaMapping : EntityMapping<Nota>
    {
        public override void Configure(EntityTypeBuilder<Nota> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Titulo).HasColumnType("varchar(50)");

            builder.Property(x => x.Descricao).HasColumnType("nvarchar(max)");
        }
    }
}
