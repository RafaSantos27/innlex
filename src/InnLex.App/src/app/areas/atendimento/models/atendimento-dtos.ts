import { EntityDto } from "../../../../core/models/entity-dto";

export interface AtendimentoListDto extends EntityDto {
    dataInicio: string;
    assunto: string;
    responsavelId: string;
    responsavel: string;
    situacao: number;
    situacaoDescricao: string;
    prioridade: number;
    prioridadeDescricao: string;
    clienteId: string;
    cliente: string;
}

export interface AtendimentoDto extends EntityDto {
    assunto: string;
    responsavel: string;
    caso: AtendimentoCasoDto | null;
    dataInicio: string;
    status: number;
    statusDescricao: string;
    prioridade: number;
    prioridadeDescricao: string;
    atendimentoClientes: AtendimentoClienteDto[];
}

export interface AtendimentoCasoDto extends EntityDto {
    titulo: string;
}

export interface AtendimentoClienteDto extends EntityDto {
    razaoSocial: string;
}

export interface AnotacaoDto extends EntityDto {
    descricao: string;
    data: string;
    privado: boolean;
    responsavel: string;
}