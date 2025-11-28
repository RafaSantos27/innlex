using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using InnLex.Domain.Identity;
using InnLex.Domain.Identity.Permissions;
using InnLex.Data;
using InnLex.Domain.Models.Pessoas;
using Microsoft.EntityFrameworkCore;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Etiquetas;

namespace InnLex.Api.Configs
{
	public static class DatabaseSeed
    {
        public static void RunDatabaseSeed(this IApplicationBuilder app)
        {
            if (app == null) throw new ArgumentException(null, nameof(app));

            IServiceScopeFactory scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();

            using var serviceScope = scopeFactory.CreateScope();

			using var context = serviceScope.ServiceProvider.GetService<ApplicationDbContext>()!;

            var usuarioId = SeedUsuario(serviceScope, context!);

            SeedQualificacao(context, usuarioId);

            SeedEtiqueta(context, usuarioId);
        }

        private static Guid SeedUsuario(IServiceScope serviceScope, ApplicationDbContext context)
        {
            UserManager<ApplicationUser> userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            var pessoa = context!.Pessoa.AsSplitQuery().FirstOrDefault(x => x.RazaoSocial == "Suporte InnLex");

            if (pessoa == null)
            {
                pessoa = new Pessoa(TipoPessoa.Fisica, "Suporte InnLex", "Suporte InnLex", TipoPerfil.Usuario);

                context!.Pessoa.Add(pessoa);

                context!.SaveChanges();
            }

            ApplicationUser user = userManager.FindByEmailAsync("suporte@innlex.com.br").Result;

            if (user == null)
            {
                var id = Guid.NewGuid();

                user = new ApplicationUser
                {
                    Id = id,
                    Pessoa = pessoa,
                    Name = "Suporte InnLex",
                    Email = "suporte@innlex.com.br",
                    NormalizedEmail = "suporte@innlex.com.br",
                    UserName = "suporte@innlex.com.br",
                    EmailConfirmed = true
                };

                userManager.CreateAsync(user, "##Innlex@@123").Wait();
            }
            else
            {
                user.Pessoa = pessoa;
                userManager.UpdateAsync(user).Wait();
            }

            var permissions = PermissionDisplay.GetPermissions();
            var claims = userManager.GetClaimsAsync(user).Result;

            foreach (var p in permissions)
            {
                var existe = claims.Any(x => x.Type == CustomClaimTypes.Permission && x.Value == p.Value);

                if (!existe)
                    userManager.AddClaimAsync(user, new Claim(CustomClaimTypes.Permission, p.Value)).Wait();
            }

            return user.Id;
        }

        private static void SeedQualificacao(ApplicationDbContext context, Guid usuarioId)
        {
            if (context.Qualificacao.Any())
                return;

            var registros = new List<Qualificacao>()
            {
                new Qualificacao("Impugnado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Requerido", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Inventariante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Agravado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Comunicante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Requerente", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Nunciante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Agravante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Adotante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Notificado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Apelado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Interpelado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Inventariado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Autor", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Reclamante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Notificante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Recorrente", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Acusado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Noticiado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Representado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Impetrante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Apelante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Opoente", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Embargado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Juiz", TipoPolo.Neutro) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Impugnante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Recorrido", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Adotado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Acusante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Réu", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Reclamado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Expropriado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Ofendido", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Noticiante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Embargante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Nunciado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Suscitado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Ofensor", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Excepto", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Interpelante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Excipiente", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Executado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Suscitante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Exequente", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Oposto", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Corrigido", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Expropriante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Representante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Corrigente", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Impetrado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Querelante", TipoPolo.Ativo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Querelado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Qualificacao("Comunicado", TipoPolo.Passivo) { CriadoEm = new DateTime(), CriadoPorId = usuarioId}
            };

            context.Qualificacao.AddRange(registros);

            context.SaveChanges();
        }

        private static void SeedEtiqueta(ApplicationDbContext context, Guid usuarioId)
        {
            if (context.Etiqueta.Any())
                return;

            var registros = new List<Etiqueta>()
            {
                new Etiqueta("Fase Sentença", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Cível", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Consumidor", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Fase Citação", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Fase Inicial", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Prazo", "", false,  new() { Recurso.Tarefa }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Tributário", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Fase Conciliação", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Audiência", "", false, new() { Recurso.Evento }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Trabalhista", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Criminal", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Fase Contestação", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId},
                new Etiqueta("Fase Audiência", "", false, new() { Recurso.ProcessosCasos }) { CriadoEm = new DateTime(), CriadoPorId = usuarioId}
            };

            context.Etiqueta.AddRange(registros);

            context.SaveChanges();
        }
    }
}
