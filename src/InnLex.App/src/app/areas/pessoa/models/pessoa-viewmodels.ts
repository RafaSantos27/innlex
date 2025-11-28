export interface AddPessoaViewModel {
  tipoPessoa: number | null;
  razaoSocial: string;
  nomeFantasia: string;
  perfil: number;
  telefones: AddTelefoneViewModel[];
  emails: AddEmailViewModel[];
  sites: AddSiteViewModel[];
  enderecos: AddEnderecoViewModel[];
  complemento: AddComplementoViewModel;
  documentacao: AddDocumentacaoViewModel;
  credenciais: AddCredencialViewModel[];
  notas: AddNotaViewModel[];
}

export interface AddTelefoneViewModel {
  tipoTelefone: number;
  numero: string;
  operadora: string;
}

export interface AddEmailViewModel {
  tipoEmail: number;
  valor: string;
}

export interface AddSiteViewModel {
  valor: string;
}

export interface AddEnderecoViewModel {
  tipoEndereco: number;
  cep: string;
  logradouro: string;
  numero: string;
  complemento: string;
  bairro: string;
  cidade: string;
  uf: string;
}

export interface AddComplementoViewModel {
  nascimento: Date | null;
  empresa: string;
  profissao: string;
  atividadeEconomica: string;
  estadoCivil: string;
  tratamento: number;
  codigo: string;
  nomePai: string;
  nomeMae: string;
  naturalidade: string;
  nacionalidade: string;
  comentarios: string;
  contaBancaria: AddContaBancariaViewModel;
}

export interface AddContaBancariaViewModel {
  tipoContaBancaria: number;
  banco: string;
  agencia: string;
  conta: string;
  pix: string;
}

export interface AddDocumentacaoViewModel {
  inscricaoFederal: string;
  inscricaoEstadual: string;
  inscricaoMunicipal: string;
  optanteSimples: boolean;
  rg: string;
  ctps: string;
  pis: string;
  tituloEleitor: string;
  cnh: string;
  passaporte: string;
  certidaoReservista: string;
}

export interface AddCredencialViewModel {
  descricao: string;
  usuario: string;
  senha: string;
  comentarios: string;
}

export interface AddNotaViewModel {
  id: string | null;
  titulo: string;
  descricao: string;
}

export interface UpdatePessoaViewModel extends AddPessoaViewModel {
  id: string;
}
