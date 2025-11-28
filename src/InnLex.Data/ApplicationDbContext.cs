using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Configuracoes;
using InnLex.Domain.Models.Equipes;
using InnLex.Domain.Models.Etiquetas;
using InnLex.Domain.Models.Pessoas;
using InnLex.Domain.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using InnLex.Domain.Models.Agenda.Prazos;
using InnLex.Domain.Models.Agenda.Tarefas;
using InnLex.Domain.Models.Agenda.Eventos;
using InnLex.Domain.Models.Agenda.Audiencia;

namespace InnLex.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        private readonly IHttpContextAccessor _accessor;

		public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IHttpContextAccessor accessor) : base(options)
        {
            _accessor = accessor;
        }

        public DbSet<Acao> Acao { get; set; }
        public DbSet<ApplicationUser> ApplicationUser { get; set; }
        public DbSet<Audiencia> Audiencia { get; set; }
        public DbSet<Caso> Caso { get; set; }
        public DbSet<CasoAcessoEnvolvido> CasoAcessoEnvolvido { get; set; }
		public DbSet<CasoCliente> CasoCliente { get; set; }
		public DbSet<CasoEnvolvido> CasoEnvolvido { get; set; }
		public DbSet<Complemento> Complemento { get; set; }
        public DbSet<Configuracao> Configuracao { get; set; }
        public DbSet<ContaBancaria> ContaBancaria { get; set; }
        public DbSet<Credencial> Credencial { get; set; }
        public DbSet<Documentacao> Documentacao { get; set; }
        public DbSet<Email> Email { get; set; }
        public DbSet<Endereco> Endereco { get; set; }
        public DbSet<Equipe> Equipe { get; set; }
        public DbSet<EquipePessoa> EquipePessoa { get; set; }
        public DbSet<Etiqueta> Etiqueta { get; set; }
        public DbSet<Evento> Evento { get; set; }
        public DbSet<Foro> Foro { get; set; }
        public DbSet<Nota> Nota { get; set; }
        public DbSet<Pasta> Pasta { get; set; }
        public DbSet<Pessoa> Pessoa { get; set; }
        public DbSet<Processo> Processo { get; set; }
        public DbSet<Qualificacao> Qualificacao { get; set; }
        public DbSet<Site> Site { get; set; }
        public DbSet<Telefone> Telefone { get; set; }
        public DbSet<Vara> Vara { get; set; }
        public DbSet<Anotacao> Anotacao { get; set; }
        public DbSet<Atendimento> Atendimento { get; set; }
        public DbSet<AtendimentoCliente> AtendimentoCliente { get; set; }
        public DbSet<Tarefa> Tarefa { get; set; }
        public DbSet<Prazo> Prazo { get; set; }
		public DbSet<RefreshToken> RefreshTokens { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            ModificationData();

			return base.SaveChangesAsync(cancellationToken);
        }

		public override int SaveChanges()
		{
            ModificationData();

			return base.SaveChanges();
		}

        private void ModificationData()
        {
			var entries = ChangeTracker
				.Entries()
				.Where(e => e.Entity is Entity
							&& (e.State == EntityState.Added || e.State == EntityState.Modified));

			foreach (var entityEntry in entries)
			{
				var userId = _accessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!Guid.TryParse(userId, out Guid parsedUserId))
                    parsedUserId = Guid.Empty;

                if (entityEntry.State == EntityState.Modified)
				{
					((Entity)entityEntry.Entity).AlteradoEm = DateTime.Now;
					((Entity)entityEntry.Entity).AlteradoPorId = parsedUserId != Guid.Empty ? parsedUserId : null;
				}
				if (entityEntry.State == EntityState.Added)
				{
					((Entity)entityEntry.Entity).CriadoEm = DateTime.Now;
					((Entity)entityEntry.Entity).CriadoPorId = parsedUserId != Guid.Empty ? parsedUserId : null;
				}
			}
		}

		public bool Commit() => SaveChanges() > 0;
    }
}
