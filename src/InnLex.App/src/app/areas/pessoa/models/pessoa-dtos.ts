import { EntityDto, EntityFullDto } from "../../../../core/models/entity-dto";

export interface PessoaListDto extends EntityDto {
    tipoPessoa: number;
    tipoPessoaDescricao: string;
    razaoSocial: string;
    tipoTelefone: number;
    tipoTelefoneDescricao: string;
    telefone: string;
    tipoEmail: number;
    tipoEmailDescricao: string;
    email: string;
    cpf: string;
    ativo: boolean;
}

export interface PessoaDto extends EntityDto {
    tipoPessoa: number;
    tipoPessoaDescricao: string;
    razaoSocial: string;
    nomeFantasia: string | null;
    perfil: number;
    perfilDescricao: string;
    complemento: ComplementoDto;
    documentacao: DocumentacaoDto;
    telefones: TelefoneDto[];
    emails: EmailDto[];
    sites: SiteDto[];
    enderecos: EnderecoDto[];
    credenciais: CredencialDto[];
}

export interface ComplementoDto extends EntityDto {
    nascimento: string | null;
    empresa: string | null;
    profissao: string | null;
    atividadeEconomica: string | null;
    estadoCivil: string | null;
    tratamento: number | null;
    tratamentoDescricao: string | null;
    codigo: string | null;
    nomePai: string | null;
    nomeMae: string | null;
    naturalidade: string | null;
    nacionalidade: string | null;
    comentarios: string | null;
    contaBancaria: ContaBancariaDto;
}

export interface ContaBancariaDto extends EntityDto {
    tipoContaBancaria: number | null;
    tipoContaBancariaDescricao: string | null;
    banco: string | null;
    agencia: string | null;
    conta: string | null;
    pix: string | null;
}

export interface DocumentacaoDto extends EntityDto {
    inscricaoFederal: string | null;
    inscricaoEstadual: string | null;
    inscricaoMunicipal: string | null;
    optanteSimples: boolean | null;
    rg: string | null;
    ctps: string | null;
    pis: string | null;
    tituloEleitor: string | null;
    cnh: string | null;
    passaporte: string | null;
    certidaoReservista: string | null;
}

export interface TelefoneDto extends EntityDto {
    tipoTelefone: number | null;
    tipoTelefoneDescricao: string | null;
    numero: string | null;
    operadora: string | null;
}

export interface EmailDto extends EntityDto {
    tipoEmail: number | null;
    tipoEmailDescricao: string | null;
    valor: string | null;
}

export interface SiteDto extends EntityDto {
    valor: string | null;
}

export interface EnderecoDto extends EntityDto {
    tipoEndereco: number | null;
    tipoEnderecoDescricao: string | null;
    cep: string | null;
    logradouro: string | null;
    numero: string | null;
    complemento: string | null;
    bairro: string | null;
    cidade: string | null;
    uf: string | null;
}

export interface CredencialDto extends EntityDto {
    descricao: string | null;
    usuario: string | null;
    senha: string | null;
    comentarios: string | null;
}

export interface NotaDto extends EntityFullDto {
    titulo: string | null;
    descricao: string | null;
    data: string;
}