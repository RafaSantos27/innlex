using InnLex.Api.Notification;
using InnLex.Api.ViewModels;
using InnLex.Api.ViewModels.Casos;
using InnLex.Data;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.StringResources;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Api.Services
{
	public interface ICasoService
	{
        Guid? Add(AddCasoViewModel viewModel);

        Guid? Update(UpdateCasoViewModel viewModel);
    }

    public class CasoService : BaseService, ICasoService
	{
		public CasoService(ApplicationDbContext context, INotificator notificator) : base(context, notificator)
        {
        }

		public Guid? Add(AddCasoViewModel viewModel)
		{
			if (!ObterPasta(viewModel.Pasta, out Pasta? pasta))
				return default;

			var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

			var caso = new Caso(pasta, viewModel.Titulo, viewModel.Descricao, viewModel.Observacao, responsavel, viewModel.TipoAcesso);

			foreach (var cliente in viewModel.Clientes)
			{
				if ((cliente.Pessoa.Id ?? Guid.Empty) == Guid.Empty && (cliente.Pessoa.Nome ?? "") == "")
					continue;

				if (!ObterPessoa(cliente.Pessoa.Id, cliente.Pessoa.Nome, out Pessoa pessoa))
					return default;

				ObterQualificacao(cliente.Qualificacao?.Nome, out Qualificacao? qualificacao);

				var casoCliente = new CasoCliente(caso, pessoa, qualificacao, false);

				caso.AdicionarCasoCliente(casoCliente);
			}

			caso.CasoClientes.First().DefinePrincipal(true);

			foreach (var envolvido in viewModel.Envolvidos)
			{
				if ((envolvido.Pessoa?.Id ?? Guid.Empty) == Guid.Empty && (envolvido.Pessoa?.Nome ?? "") == "")
					continue;

				if (!ObterPessoa(envolvido.Pessoa?.Id, envolvido.Pessoa?.Nome, out Pessoa pessoa))
					return default;

				ObterQualificacao(envolvido.Qualificacao?.Nome, out Qualificacao? qualificacao);

				var casoEnvolvido = new CasoEnvolvido(caso, pessoa, qualificacao);

				caso.AdicionarCasoEnvolvido(casoEnvolvido);
			}

			if (!ExecuteValidation(new ValidatorCasoValido(), caso)) return default;

			if (viewModel.Processo)
			{
				if (!ObterVara(viewModel.Vara, out Vara? vara))
					return default;

				if (!ObterForo(viewModel.Foro, out Foro? foro))
					return default;

				if (!ObterAcao(viewModel.Acao, out Acao? acao))
					return default;

				var processo = new Processo(
					caso,
					viewModel.TipoInstancia,
					viewModel.Numero,
					viewModel.Juizo,
					vara,
					foro,
					acao,
					viewModel.Link,
					viewModel.ValorCausa,
					viewModel.DataDistribuicao,
					viewModel.ValorCondenacao);

				if (!ExecuteValidation(new ValidatorProcessoValido(), processo)) return default;

				caso.SetProcesso(processo);
			}

			_context.Caso.Add(caso);

			if (!(_context.SaveChanges() > 0))
				Notify(ContextStrings.RecordNotSaved);

			return caso.Id;
		}

		public Guid? Update(UpdateCasoViewModel viewModel)
		{
#pragma warning disable CS8602

			var caso = _context.Caso
				.Include(x => x.Pasta)
				.Include(x => x.CasoClientes)
					.ThenInclude(x => x.Pessoa)
				.Include(x => x.CasoClientes)
					.ThenInclude(x => x.Qualificacao)
				.Include(x => x.CasoEnvolvidos)
					.ThenInclude(x => x.Pessoa)
				.Include(x => x.CasoEnvolvidos)
					.ThenInclude(x => x.Qualificacao)
				.Include(x => x.Processo)
					.ThenInclude(x => x.Vara)
				.Include(x => x.Processo)
					.ThenInclude(x => x.Foro)
				.Include(x => x.Processo)
					.ThenInclude(x => x.Acao)
				.Include(x => x.Responsavel)
				.First();

#pragma warning restore CS8602

			if (!ObterPasta(viewModel.Pasta, out Pasta? pasta))
				return default;		

			var responsavel = _context.Pessoa.First(x => x.Id == viewModel.Responsavel);

			caso.UpdateData(pasta, viewModel.Titulo, viewModel.Descricao, viewModel.Observacao, responsavel, viewModel.TipoAcesso);

			var idsClientesManter = new List<Guid>();

			var idClientePrincipal = viewModel.Clientes.First().Pessoa.Id;
			
			foreach (var cliente in viewModel.Clientes)
			{
				if ((cliente.Pessoa.Id ?? Guid.Empty) == Guid.Empty && (cliente.Pessoa.Nome ?? "") == "")
					continue;

				if (!ObterPessoa(cliente.Pessoa.Id, cliente.Pessoa.Nome, out Pessoa pessoa))
					return default;

				ObterQualificacao(cliente.Qualificacao?.Nome, out Qualificacao? qualificacao);

				var casoCliente = caso.CasoClientes.FirstOrDefault(x => x.Pessoa.Id == pessoa.Id);

				if (casoCliente != null)
				{
					casoCliente.UpdateData(pessoa, qualificacao);
					casoCliente.DefinePrincipal(casoCliente.Pessoa.Id == idClientePrincipal);
					caso.AtualizarCasoCliente(casoCliente);
					_context.CasoCliente.Update(casoCliente);
				}
				else
				{
					casoCliente = new CasoCliente(caso, pessoa, qualificacao, false);
                    casoCliente.DefinePrincipal(casoCliente.Pessoa.Id == idClientePrincipal);
                    caso.AdicionarCasoCliente(casoCliente);
					_context.CasoCliente.Add(casoCliente);
				}

				idsClientesManter.Add(casoCliente.Id);
			}

			var clientesRemover = caso.CasoClientes.Where(x => !idsClientesManter.Any(y => y == x.Id)).ToList();

			clientesRemover.ForEach(x =>
			{
				caso.RemoverCasoCliente(x.Id);
				_context.CasoCliente.Remove(x);
			});

			var idsEnvolvidosManter = new List<Guid>();

			foreach (var envolvido in viewModel.Envolvidos)
			{
				if ((envolvido.Pessoa?.Id ?? Guid.Empty) == Guid.Empty && (envolvido.Pessoa?.Nome ?? "") == "")
					continue;

				if (!ObterPessoa(envolvido.Pessoa?.Id, envolvido.Pessoa?.Nome, out Pessoa pessoa))
					return default;

				ObterQualificacao(envolvido.Qualificacao?.Nome, out Qualificacao? qualificacao);

				var casoEnvolvido = caso.CasoEnvolvidos.FirstOrDefault(x => x.Pessoa.Id == pessoa.Id);

				if (casoEnvolvido != null)
				{
					casoEnvolvido.UpdateData(pessoa, qualificacao);
					caso.AtualizarCasoEnvolvido(casoEnvolvido);
					_context.CasoEnvolvido.Update(casoEnvolvido);
				}
				else
				{
					casoEnvolvido = new CasoEnvolvido(caso, pessoa, qualificacao);
					caso.AdicionarCasoEnvolvido(casoEnvolvido);
					_context.CasoEnvolvido.Add(casoEnvolvido);
				}

				idsEnvolvidosManter.Add(casoEnvolvido.Id);
			}

			var envolvidosRemover = caso.CasoEnvolvidos.Where(x => !idsEnvolvidosManter.Any(y => y == x.Id)).ToList();

			envolvidosRemover.ForEach(x =>
			{
				caso.RemoverCasoEnvolvido(x.Id);
				_context.CasoEnvolvido.Remove(x);
			});

			if (!ExecuteValidation(new ValidatorCasoValido(), caso)) return default;

			if (viewModel.Processo)
			{
				if (!ObterVara(viewModel.Vara, out Vara? vara))
					return default;

				if (!ObterForo(viewModel.Foro, out Foro? foro))
					return default;

				if (!ObterAcao(viewModel.Acao, out Acao? acao))
					return default;

				Processo processo;

				if (caso.Processo != null)
				{
					processo = caso.Processo;

					processo.UpdateData(
						viewModel.TipoInstancia,
						viewModel.Numero,
						viewModel.Juizo,
						vara,
						foro,
						acao,
						viewModel.Link,
						viewModel.ValorCausa,
						viewModel.DataDistribuicao,
						viewModel.ValorCondenacao);

					caso.SetProcesso(processo);
					_context.Processo.Update(processo);
				}
				else
				{
					processo = new Processo(
						caso,
						viewModel.TipoInstancia,
						viewModel.Numero,
						viewModel.Juizo,
						vara,
						foro,
						acao,
						viewModel.Link,
						viewModel.ValorCausa,
						viewModel.DataDistribuicao,
						viewModel.ValorCondenacao);

					caso.SetProcesso(processo);
					_context.Processo.Add(processo);
				}

				if (!ExecuteValidation(new ValidatorProcessoValido(), processo)) return default;
			}

			_context.Caso.Update(caso);

			if (!(_context.SaveChanges() > 0))
				Notify(ContextStrings.RecordNotSaved);

			return caso.Id;
		}

		private bool ObterPasta(AutocompleteViewModel? model, out Pasta? pasta)
		{
			pasta = null;

			if (model == null)
				return true;

			if (model.Id != null)
			{
				pasta = _context.Pasta.First(x => x.Id == model.Id);
				return true;
			}

			pasta = _context.Pasta.FirstOrDefault(x => x.Nome.ToLower() == model.Nome.ToLower());

			if ((model.Nome ?? "") != "" && pasta == null)
			{
				pasta = new Pasta(model.Nome!);

				if (!ExecuteValidation(new ValidatorPastaValido(), pasta)) return false;

				_context.Pasta.Add(pasta);
			}

			return true;
		}

		private bool ObterPessoa(Guid? id, string? nome, out Pessoa pessoa)
		{
			if ((id ?? Guid.Empty) != Guid.Empty)
				pessoa = _context.Pessoa.First(x => x.Id == id);
			else
			{
				pessoa = new Pessoa(TipoPessoa.Fisica, nome!, nome!, TipoPerfil.Contato);

				if (!ExecuteValidation(new ValidatorPessoaValido(), pessoa)) return false;

				_context.Pessoa.Add(pessoa);
			}

			return true;
		}

		private bool ObterQualificacao(string? nome, out Qualificacao? qualificacao)
		{
			qualificacao = null;

			if ((nome ?? "") != "")
				qualificacao = _context.Qualificacao.First(x => x.Nome.ToLower() == nome!.ToLower());

			return true;
		}

		private bool ObterVara(AutocompleteViewModel? model, out Vara? vara)
		{
			vara = null;

			if (model == null)
				return true;

			if (model.Id != null)
			{
				vara = _context.Vara.First(x => x.Id == model.Id);
				return true;
			}

			if ((model.Nome ?? "") != "")
			{
				vara = _context.Vara.FirstOrDefault(x => x.Nome.ToLower() == model.Nome);

				if (vara == null)
				{
					vara = new Vara(model.Nome!);

					if (!ExecuteValidation(new ValidatorVaraValido(), vara)) return false;
				}
			}

			return true;
		}

		private bool ObterForo(AutocompleteViewModel? model, out Foro? foro)
		{
			foro = null;

			if (model == null)
				return true;

			if (model.Id != null)
			{
				foro = _context.Foro.First(x => x.Id == model.Id);
				return true;
			}

			if ((model.Nome ?? "") != "")
			{
				foro = _context.Foro.FirstOrDefault(x => x.Nome.ToLower() == model.Nome);

				if (foro == null)
				{
					foro = new Foro(model.Nome!);

					if (!ExecuteValidation(new ValidatorForoValido(), foro)) return false;
				}
			}

			return true;
		}

		private bool ObterAcao(AutocompleteViewModel? model, out Acao? acao)
		{
			acao = null;

			if (model == null)
				return true;

			if (model.Id != null)
			{
				acao = _context.Acao.First(x => x.Id == model.Id);
				return true;
			}

			if ((model.Nome ?? "") != "")
			{
				acao = _context.Acao.FirstOrDefault(x => x.Nome.ToLower() == model.Nome);

				if (acao == null)
				{
					acao = new Acao(model.Nome!);

					if (!ExecuteValidation(new ValidatorAcaoValido(), acao)) return false;
				}
			}

			return true;
		}
	}
}
