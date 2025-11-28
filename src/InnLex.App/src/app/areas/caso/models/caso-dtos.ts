import { EntityDto } from '../../../../core/models/entity-dto';

export interface CasoListDto extends EntityDto {
  processo: boolean;
  titulo: string;
  tipo: string;
  clienteId: string;
  cliente: string;
  pasta: string;
  processoNumero: string;
}

export interface CasoDto extends EntityDto {
  processo: boolean;
  processoNumero: string | null;
  pasta: CasoPastaDto | null;
  clientes: CasoClienteDto[];
  envolvidos: CasoEnvolvidoDto[] | null;
  titulo: string;
  descricao: string;
  observacao: string;
  responsavelId: string;
  responsavel: string;
  tipoAcesso: number;
  tipoAcessoDescricao: string;
  tipoInstancia: number | null;
  tipoInstanciaDescricao: string | null;
  numero: string;
  juizo: number | null;
  vara: CasoVaraDto | null;
  foro: CasoForoDto | null;
  acao: AcaoDto | null;
  link: string;
  valorCausa: number | null;
  dataDistribuicao: Date | null;
  valorCondenacao: number | null;
}

export interface CasoPastaDto extends EntityDto {
  nome: string;
}

export interface CasoClienteDto extends EntityDto {
  pessoa: CasoClientePessoaDto;
  qualificacao: CasoClienteQualificacaoDto | null;
  principal: boolean;
}

export interface CasoClientePessoaDto extends EntityDto {
  razaoSocial: string;
}

export interface CasoClienteQualificacaoDto extends EntityDto {
  nome: string;
}

export interface CasoEnvolvidoDto extends EntityDto {
  pessoa: CasoEnvolvidoPessoaDto;
  qualificacao: CasoEnvolvidoQualificacaoDto | null;
}

export interface CasoEnvolvidoPessoaDto extends EntityDto {
  razaoSocial: string;
}

export interface CasoEnvolvidoQualificacaoDto extends EntityDto {
  nome: string;
}

export interface CasoVaraDto extends EntityDto {
  nome: string;
}

export interface CasoForoDto extends EntityDto {
  nome: string;
}

export interface AcaoDto extends EntityDto {
  nome: string;
}
