using InnLex.Api.Notification;
using InnLex.Api.ViewModels.Atendimentos;
using InnLex.Data;
using InnLex.Domain.Identity;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Domain.Models.Casos;
using InnLex.Domain.Models.Pessoas;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Api.Services
{
	public interface IAtendimentoService
    {
        Guid? Add(AddAtendimentoViewModel viewModel);

        Guid? Update(UpdateAtendimentoViewModel viewModel);

        Guid? AddAnotacao(Guid id, string texto, bool privado);

        Guid? UpdateAnotacao(Guid id, string texto, bool privado);

        Guid? Encerrar(Guid id);

        Guid? Reabrir(Guid id);
    }

    public class AtendimentoService : BaseService, IAtendimentoService
    {
        private readonly IAspNetUser _user;
        private readonly UserManager<ApplicationUser> _userManaManager;

        public AtendimentoService(
			IAspNetUser user,
			UserManager<ApplicationUser> userManaManager,
			ApplicationDbContext context,
			INotificator notificator) : base(context, notificator)
        {
            _user = user;
            _userManaManager = userManaManager;

		}

        public Guid? Add(AddAtendimentoViewModel viewModel)
        {
            var responsavel = _userManaManager.Users.Include(x => x.Pessoa).Where(x => x.Id == _user.ObterUserId()).First().Pessoa;

            Caso? caso = null;

            if ((viewModel.Caso?.Id ?? Guid.Empty) != Guid.Empty)
                caso = _context.Caso.First(x => x.Id == viewModel.Caso!.Id);

            var atendimento = new Atendimento(viewModel.Assunto, responsavel, caso, DateTime.Now, SituacaoAtendimento.EmAndamento, viewModel.Prioridade);

            foreach (var cliente in viewModel.Clientes)
            {
                if ((cliente.Id ?? Guid.Empty) == Guid.Empty && (cliente.Nome ?? "") == "")
                    continue;

                Pessoa pessoa;

                if ((cliente.Id ?? Guid.Empty) != Guid.Empty)
                    pessoa = _context.Pessoa.First(x => x.Id == cliente.Id)!;
                else
                {
                    pessoa = new Pessoa(TipoPessoa.Fisica, cliente.Nome!, cliente.Nome!, TipoPerfil.Contato);

                    if (!ExecuteValidation(new ValidatorPessoaValido(), pessoa)) return null;
                    _context.Pessoa.Add(pessoa);
                }

                var atendimentoCliente = new AtendimentoCliente(atendimento, pessoa, false);

                atendimento.AdicionarAtendimentoCliente(atendimentoCliente);
            }

            atendimento.AtendimentoClientes.First().DefinePrincipal(true);

            var anotacao = new Anotacao(viewModel.Anotacao, DateTime.Now, viewModel.Privado, responsavel, atendimento);

            if (!ExecuteValidation(new ValidatorAnotacaoValido(), anotacao)) return null;

            _context.Anotacao.Add(anotacao);

            atendimento.AdicionarAnotacao(anotacao);

            if (!ExecuteValidation(new ValidatorsAtendimentoValido(), atendimento)) return default;

            _context.Atendimento.Add(atendimento);

            if (!(_context.SaveChanges() > 0))
                Notify("Não foi possível salvar as alterações!");

            return atendimento.Id;
        }

        public Guid? Update(UpdateAtendimentoViewModel viewModel)
        {
            var atendimento = _context.Atendimento
                                                  .Include(x => x.AtendimentoClientes)
                                                  .ThenInclude(x => x.Pessoa)
                                                  .Include(x => x.Caso)
                                                  .Include(x => x.Anotacoes)
                                                  .First(x => x.Id == viewModel.Id);

            atendimento.UpdateDate(viewModel.Assunto, atendimento.DataInicio, atendimento.Status, viewModel.Prioridade);

            Caso? caso = null;

            if ((viewModel.Caso?.Id ?? Guid.Empty) == Guid.Empty && atendimento.Caso != null)
                atendimento.RemoveCaso();

            if ((viewModel.Caso?.Id ?? Guid.Empty) != Guid.Empty)
                caso = _context.Caso.First(x => x.Id == viewModel.Caso!.Id);

            if (atendimento.Caso?.Id != caso?.Id)
                atendimento.SetCaso(caso!);

            var idsClientesManter = new List<Guid>();

            var idClientePrincipal = viewModel.Clientes.First().Id;

            foreach (var cliente in viewModel.Clientes)
            {
                if ((cliente.Id ?? Guid.Empty) == Guid.Empty && (cliente.Nome ?? "") == "")
                    continue;

                if (!ObterPessoa(cliente.Id, cliente.Nome, out Pessoa pessoa))
                    return default;

                var atendimentoCliente = atendimento.AtendimentoClientes.FirstOrDefault(x => x.Pessoa.Id == pessoa.Id);

                if (atendimentoCliente != null)
                {
                    atendimentoCliente.DefinePrincipal(atendimentoCliente.Pessoa.Id == idClientePrincipal);
                    atendimento.AtualizarAtendimentoCliente(atendimentoCliente);
                    _context.AtendimentoCliente.Update(atendimentoCliente);
                }
                else
                {
                    atendimentoCliente = new AtendimentoCliente(atendimento, pessoa, false);
                    atendimentoCliente.DefinePrincipal(atendimentoCliente.Pessoa.Id == idClientePrincipal);
                    atendimento.AdicionarAtendimentoCliente(atendimentoCliente);
                    _context.AtendimentoCliente.Add(atendimentoCliente);
                }

                idsClientesManter.Add(atendimentoCliente.Id);
            }

            var clientesRemover = atendimento.AtendimentoClientes.Where(x => !idsClientesManter.Any(y => y == x.Id)).ToList();

            clientesRemover.ForEach(x =>
            {
                atendimento.RemoverAtendimentoCliente(x.Id);
                _context.AtendimentoCliente.Remove(x);
            });

            var primeiraAnotacao = atendimento.Anotacoes.OrderBy(x => x.Data).First();

            primeiraAnotacao.Update(viewModel.Anotacao, primeiraAnotacao.Data, viewModel.Privado);

            _context.Anotacao.Update(primeiraAnotacao);

            if (!ExecuteValidation(new ValidatorsAtendimentoValido(), atendimento)) return default;

            _context.Atendimento.Update(atendimento);

            if (!(_context.SaveChanges() > 0))
                Notify("Não foi possível salvar as alterações!");

            return atendimento.Id;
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

        public Guid? AddAnotacao(Guid id, string texto, bool privado)
        {
            var atendimento = _context.Atendimento.IgnoreAutoIncludes().FirstOrDefault(x => x.Id == id);

            if (atendimento == null)
            {
                Notify("Atendimento inexistente!");
                return null;
            }

			var responsavel = _userManaManager.Users.Include(x => x.Pessoa).Where(x => x.Id == _user.ObterUserId()).First().Pessoa;

            var anotacao = new Anotacao(texto, DateTime.Now, privado, responsavel, atendimento);

            _context.Anotacao.Add(anotacao);

            if (!ExecuteValidation(new ValidatorAnotacaoValido(), anotacao)) return default;

            if (!(_context.SaveChanges() > 0))
            {
				Notify("Não foi possível salvar as alterações!");
                return null;
			}

            return anotacao.Id;
        }

        public Guid? UpdateAnotacao(Guid id, string texto, bool privado)
        {
            var anotacao = _context.Anotacao.IgnoreAutoIncludes().FirstOrDefault(x => x.Id == id);

            if (anotacao == null)
            {
                Notify("Anotação inexistente!");
                return null;
            }

            anotacao.Update(texto, anotacao.Data, privado);

            _context.Anotacao.Update(anotacao);

            if (!ExecuteValidation(new ValidatorAnotacaoValido(), anotacao)) return default;

            if (!(_context.SaveChanges() > 0))
            {
                Notify("Não foi possível salvar as alterações!");
                return null;
            }

            return anotacao.Id;
        }

        public Guid? Encerrar(Guid id)
        {
            var atendimento = _context.Atendimento.IgnoreAutoIncludes().First(x => x.Id == id);

            atendimento.Encerrar();
            atendimento.AlterarStatus();

            _context.Atendimento.Update(atendimento);

            if (!(_context.SaveChanges() > 0))
                Notify("Não foi possível salvar as alterações!");

            return atendimento.Id;
        }

        public Guid? Reabrir(Guid id)
        {
            var atendimento = _context.Atendimento.IgnoreAutoIncludes().First(x => x.Id == id);

            atendimento.Reabrir();
            atendimento.AlterarStatus();

            _context.Atendimento.Update(atendimento);

            if (!(_context.SaveChanges() > 0))
                Notify("Não foi possível salvar as alterações!");

            return atendimento.Id;
        }
    }
}
