using InnLex.Api.Notification;
using InnLex.Api.ViewModels.Pessoas;
using InnLex.Data;
using InnLex.Domain.Models.Pessoas;
using InnLex.Shared.StringResources;
using Microsoft.EntityFrameworkCore;


namespace InnLex.Api.Services
{
    public interface IPessoaService
    {
        Guid? Add(AddPessoaViewModel viewModel);

        Guid? Update(UpdatePessoaViewModel viewModel);

        bool Delete(Guid id);
    }

    public class PessoaService : BaseService, IPessoaService
    {
        public PessoaService(ApplicationDbContext context, INotificator notificator) : base(context, notificator)
        {
        }

        public Guid? Add(AddPessoaViewModel viewModel)
        {
            var pessoa = new Pessoa(viewModel.TipoPessoa, viewModel.RazaoSocial, viewModel.NomeFantasia, viewModel.Perfil);

            var complemento = new Complemento(pessoa,
                                              viewModel.Complemento.Nascimento?.Date,
                                              viewModel.Complemento.Empresa,
                                              viewModel.Complemento.Profissao,
                                              viewModel.Complemento.AtividadeEconomica,
                                              viewModel.Complemento.EstadoCivil,
                                              viewModel.Complemento.Tratamento,
                                              viewModel.Complemento.Codigo,
                                              viewModel.Complemento.NomePai,
                                              viewModel.Complemento.NomeMae,
                                              viewModel.Complemento.Naturalidade,
                                              viewModel.Complemento.Nacionalidade,
                                              viewModel.Complemento.Comentarios);

            var contaBancaria = new ContaBancaria(complemento,
                                                  viewModel.Complemento.ContaBancaria.TipoContaBancaria,
                                                  viewModel.Complemento.ContaBancaria.Banco,
                                                  viewModel.Complemento.ContaBancaria.Agencia,
                                                  viewModel.Complemento.ContaBancaria.Conta,
                                                  viewModel.Complemento.ContaBancaria.Pix);

            complemento.SetContaBancaria(contaBancaria);

            pessoa.SetComplemento(complemento);

            var documentacao = new Documentacao(pessoa,
                                                viewModel.Documentacao.InscricaoFederal,
                                                viewModel.Documentacao.InscricaoEstadual,
                                                viewModel.Documentacao.InscricaoMunicipal,
                                                viewModel.Documentacao.OptanteSimples,
                                                viewModel.Documentacao.Rg,
                                                viewModel.Documentacao.Ctps,
                                                viewModel.Documentacao.Pis,
                                                viewModel.Documentacao.TituloEleitor,
                                                viewModel.Documentacao.Cnh,
                                                viewModel.Documentacao.Passaporte,
                                                viewModel.Documentacao.CertidaoReservista);

            pessoa.SetDocumentacao(documentacao);

            foreach (var telefone in viewModel.Telefones)
            {
                if ((telefone.Numero ?? "") == "")
                    continue;

                var novoTelefone = new Telefone(pessoa, telefone.TipoTelefone, telefone.Numero!, telefone.Operadora);
                pessoa.AdicionarTelefone(novoTelefone);
            }

            foreach (var email in viewModel.Emails)
            {
                if ((email.Valor ?? "") == "")
                    continue;

                var novoEmail = new Email(pessoa, email.TipoEmail, email.Valor!);
                pessoa.AdicionarEmail(novoEmail);
            }

            foreach (var site in viewModel.Sites)
            {
                if ((site.Valor ?? "") == "")
                    continue;

                var novoSite = new Site(pessoa, site.Valor!);
                pessoa.AdicionarSite(novoSite);
            }

            foreach (var endereco in viewModel.Enderecos)
            {
                if ((endereco.Cep ?? "") == ""
                    && (endereco.Logradouro ?? "") == ""
                    && (endereco.Numero ?? "") == ""
                    && (endereco.Complemento ?? "") == ""
                    && (endereco.Bairro ?? "") == ""
                    && (endereco.Cidade ?? "") == ""
                    && (endereco.Uf ?? "") == "")
                    continue;

                var novoEndereco = new Endereco(pessoa,
                                                endereco.TipoEndereco,
                                                endereco.Cep!,
                                                endereco.Logradouro!,
                                                endereco.Numero!,
                                                endereco.Complemento!,
                                                endereco.Bairro!,
                                                endereco.Cidade!,
                                                endereco.Uf!);
                pessoa.AdicionarEndereco(novoEndereco);
            }

            foreach (var credencial in viewModel.Credenciais)
            {
                if ((credencial.Descricao ?? "") == ""
                    && (credencial.Usuario ?? "") == ""
                    && (credencial.Senha ?? "") == ""
                    && (credencial.Comentarios ?? "") == "")
                    continue;

                var novaCredencial = new Credencial(pessoa, credencial.Descricao ?? "", credencial.Usuario ?? "", credencial.Senha ?? "", credencial.Comentarios ?? "");
                pessoa.AdicionarCredencial(novaCredencial);
            }

            foreach (var nota in viewModel.Notas)
            {
                if ((nota.Titulo ?? "") == ""
                    && (nota.Descricao ?? "") == "")
                    continue;

                var novaNota = new Nota(pessoa, nota.Titulo ?? "", nota.Descricao ?? "", DateTime.Now);
                pessoa.AdicionarNota(novaNota);
            }

            if (!ExecuteValidation(new ValidatorPessoaValido(), pessoa)) return default;

            _context.Pessoa.Add(pessoa);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotSaved);

            return pessoa.Id;
        }

        public Guid? Update(UpdatePessoaViewModel viewModel)
        {
            var pessoa = _context.Pessoa.Include(x => x.Complemento)
                                        .ThenInclude(x => x.ContaBancaria)
                                        .Include(x => x.Documentacao)
                                        .Include(x => x.Telefones)
                                        .Include(x => x.Emails)
                                        .Include(x => x.Sites)
                                        .Include(x => x.Enderecos)
                                        .Include(x => x.Credenciais)
                                        .Include(x => x.Notas)
                                        .First(x => x.Id == viewModel.Id);

            pessoa.UpdateData(viewModel.TipoPessoa, viewModel.RazaoSocial, viewModel.NomeFantasia, viewModel.Perfil);

            if (viewModel.Complemento != null)
            {
                if (pessoa.Complemento != null)
                {
					pessoa.Complemento.UpdateData(
						viewModel.Complemento.Nascimento?.Date,
						viewModel.Complemento.Empresa,
						viewModel.Complemento.Profissao,
						viewModel.Complemento.AtividadeEconomica,
						viewModel.Complemento.EstadoCivil,
						viewModel.Complemento.Tratamento,
						viewModel.Complemento.Codigo,
						viewModel.Complemento.NomePai,
						viewModel.Complemento.NomeMae,
						viewModel.Complemento.Naturalidade,
						viewModel.Complemento.Nacionalidade,
						viewModel.Complemento.Comentarios);

                    _context.Complemento.Update(pessoa.Complemento);
				}
                else
                {
					pessoa.SetComplemento(new(
						pessoa,
						viewModel.Complemento.Nascimento,
						viewModel.Complemento.Empresa,
						viewModel.Complemento.Profissao,
						viewModel.Complemento.AtividadeEconomica,
						viewModel.Complemento.EstadoCivil,
						viewModel.Complemento.Tratamento,
						viewModel.Complemento.Codigo,
						viewModel.Complemento.NomePai,
						viewModel.Complemento.NomeMae,
						viewModel.Complemento.Naturalidade,
						viewModel.Complemento.Nacionalidade,
						viewModel.Complemento.Comentarios));

                    _context.Complemento.Add(pessoa.Complemento!);
				}
            }

            if (viewModel.Complemento?.ContaBancaria != null)
            {
                if (pessoa.Complemento?.ContaBancaria != null)
                {
					pessoa.Complemento?.ContaBancaria.UpdateData(
						viewModel.Complemento.ContaBancaria.TipoContaBancaria,
						viewModel.Complemento.ContaBancaria.Banco,
						viewModel.Complemento.ContaBancaria.Agencia,
						viewModel.Complemento.ContaBancaria.Conta,
						viewModel.Complemento.ContaBancaria.Pix);

                    _context.ContaBancaria.Update(pessoa.Complemento!.ContaBancaria);
				}
                else
                {
					pessoa.Complemento?.SetContaBancaria(new(
						pessoa.Complemento,
						viewModel.Complemento.ContaBancaria.TipoContaBancaria,
						viewModel.Complemento.ContaBancaria.Banco,
						viewModel.Complemento.ContaBancaria.Agencia,
						viewModel.Complemento.ContaBancaria.Conta,
						viewModel.Complemento.ContaBancaria.Pix));

                    _context.ContaBancaria.Add(pessoa.Complemento!.ContaBancaria);
				}
			}

            if (viewModel.Documentacao != null)
            {
                if (pessoa.Documentacao != null)
                {
					pessoa.Documentacao?.UpdateDate(
						viewModel.Documentacao.InscricaoFederal,
						viewModel.Documentacao.InscricaoEstadual,
						viewModel.Documentacao.InscricaoMunicipal,
						viewModel.Documentacao.OptanteSimples,
						viewModel.Documentacao.Rg,
						viewModel.Documentacao.Ctps,
						viewModel.Documentacao.Pis,
						viewModel.Documentacao.TituloEleitor,
						viewModel.Documentacao.Cnh,
						viewModel.Documentacao.Passaporte,
						viewModel.Documentacao.CertidaoReservista);

                    _context.Documentacao.Update(pessoa.Documentacao!);
				}
                else
                {
					pessoa.SetDocumentacao(new(
						pessoa,
						viewModel.Documentacao.InscricaoFederal,
						viewModel.Documentacao.InscricaoEstadual,
						viewModel.Documentacao.InscricaoMunicipal,
						viewModel.Documentacao.OptanteSimples,
						viewModel.Documentacao.Rg,
						viewModel.Documentacao.Ctps,
						viewModel.Documentacao.Pis,
						viewModel.Documentacao.TituloEleitor,
						viewModel.Documentacao.Cnh,
						viewModel.Documentacao.Passaporte,
						viewModel.Documentacao.CertidaoReservista));

                    _context.Documentacao.Add(pessoa.Documentacao!);
				}
			}

            foreach (var telefone in pessoa.Telefones)
                _context.Telefone.Remove(telefone);

            pessoa.LimparTelefones();

            foreach (var telefone in viewModel.Telefones)
            {
                if ((telefone.Numero ?? "") == "")
                    continue;

                var novoTelefone = new Telefone(pessoa, telefone.TipoTelefone, telefone.Numero!, telefone.Operadora);
                pessoa.AdicionarTelefone(novoTelefone);
                _context.Telefone.Add(novoTelefone);
            }

            foreach (var email in pessoa.Emails)
                _context.Email.Remove(email);

            pessoa.LimparEmails();

            foreach (var email in viewModel.Emails)
            {
                if ((email.Valor ?? "") == "")
                    continue;

                var novoEmail = new Email(pessoa, email.TipoEmail, email.Valor!);
                pessoa.AdicionarEmail(novoEmail);
                _context.Email.Add(novoEmail);
            }

            foreach (var site in pessoa.Sites)
                _context.Site.Remove(site);

            pessoa.LimparSites();

            foreach (var site in viewModel.Sites)
            {
                if ((site.Valor ?? "") == "")
                    continue;

                var novoSite = new Site(pessoa, site.Valor!);
                pessoa.AdicionarSite(novoSite);
                _context.Site.Add(novoSite);
            }

            foreach (var endereco in pessoa.Enderecos)
                _context.Endereco.Remove(endereco);

            pessoa.LimparEnderecos();

            foreach (var endereco in viewModel.Enderecos)
            {
                if ((endereco.Cep ?? "") == ""
                    && (endereco.Logradouro ?? "") == ""
                    && (endereco.Numero ?? "") == ""
                    && (endereco.Complemento ?? "") == ""
                    && (endereco.Bairro ?? "") == ""
                    && (endereco.Cidade ?? "") == ""
                    && (endereco.Uf ?? "") == "")
                    continue;

                var novoEndereco = new Endereco(pessoa,
                                                endereco.TipoEndereco,
                                                endereco.Cep!,
                                                endereco.Logradouro!,
                                                endereco.Numero!,
                                                endereco.Complemento!,
                                                endereco.Bairro!,
                                                endereco.Cidade!,
                                                endereco.Uf!);
                pessoa.AdicionarEndereco(novoEndereco);
                _context.Endereco.Add(novoEndereco);
            }

            foreach (var credencial in pessoa.Credenciais)
                _context.Credencial.Remove(credencial);

            pessoa.LimparCredenciais();

            foreach (var credencial in viewModel.Credenciais)
            {
                if ((credencial.Descricao ?? "") == ""
                    && (credencial.Usuario ?? "") == ""
                    && (credencial.Senha ?? "") == ""
                    && (credencial.Comentarios ?? "") == "")
                    continue;

                var novaCredencial = new Credencial(pessoa, credencial.Descricao ?? "", credencial.Usuario ?? "", credencial.Senha ?? "", credencial.Comentarios ?? "");
                pessoa.AdicionarCredencial(novaCredencial);
                _context.Credencial.Add(novaCredencial);
            }

            var notasAtualizar = pessoa.Notas.Where(x => viewModel.Notas.Any(y => y.Id == x.Id)).ToList();

            foreach(var notaAtualizar in notasAtualizar)
            {
                var nota = viewModel.Notas.First(x => x.Id == notaAtualizar.Id);

                if (nota.Titulo != notaAtualizar.Titulo || nota.Descricao != notaAtualizar.Descricao)
                {
                    notaAtualizar.Update(nota.Titulo, nota.Descricao);
                    _context.Nota.Update(notaAtualizar);
                }
            }

            var notasRemover = pessoa.Notas.Where(x => !viewModel.Notas.Any(y => y.Id != null && y.Id == x.Id)).ToList();

            foreach (var nota in notasRemover)
            {
                pessoa.RemoveverNota(nota);
                _context.Nota.Remove(nota);
            }

            var notasIncluir = viewModel.Notas.Where(x => x.Id == null).ToList();

            foreach (var nota in notasIncluir)
            {
                if ((nota.Titulo ?? "") == ""
                    && (nota.Descricao ?? "") == "")
                    continue;

                var novaNota = new Nota(pessoa, nota.Titulo ?? "", nota.Descricao ?? "", DateTime.Now);
                pessoa.AdicionarNota(novaNota);
                _context.Nota.Add(novaNota);
            }

            if (!ExecuteValidation(new ValidatorPessoaValido(), pessoa)) return default;

            _context.Pessoa.Update(pessoa);

            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotUpdated);


            return pessoa.Id;
        }

        public bool Delete(Guid id)
        {
            var pessoa = _context.Pessoa.FirstOrDefault(x => x.Id == id);

            if (pessoa == null)
            {
                Notify("Pessoa não encontrada.");
                return false;
            }

            // Soft delete - alterar status para inativo
            pessoa.AlterarStatus();
            _context.Pessoa.Update(pessoa);

            if (!(_context.SaveChanges() > 0))
            {
                Notify("Erro ao excluir pessoa.");
                return false;
            }

            return true;
        }
    }
}
