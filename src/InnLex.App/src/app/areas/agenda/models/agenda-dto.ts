import { EntityDto } from '../../../../core/models/entity-dto';

export interface AgendaDto extends EntityDto {
  typeSchedule: string;
  title: string;
  start: string;
  end: string;
  allDay: boolean;
  object: any;
  color: string;
}

export interface TarefaDto extends EntityDto {
  descricao: string;
  data: Date;
  tipo: number | null;
  tipoDescricao: string | null;
  prioridade: number;
  prioridadeDescricao: string;
  recorrencia: number | null;
  recorrenciaDescricao: string | null;
  recorrenciaFim: Date | null;
  recorrenciaReferencia: string | null;
  caso: TarefaCasoDto | null;
  atendimento: TarefaAtendimentoDto | null;
  responsavelId: string;
  responsavel: string;
}

export interface TarefaCasoDto extends EntityDto {
  processo: boolean;
  titulo: string;
}

export interface TarefaAtendimentoDto extends EntityDto {
  assunto: string;
}

export interface PrazoDto extends EntityDto {
  titulo: string;
  dataLimite: Date;
  alerta: number;
  tipoAlerta: number;
  tipoAlertaDescricao: string;
  observacao: string;
  caso: PrazoCasoDto;
  responsavelId: string;
  responsavel: string;
}

export interface PrazoCasoDto extends EntityDto {
  processo: boolean;
  titulo: string;
}

export interface EventoDto extends EntityDto {
    titulo: string;
    dataInicio: Date;
    horaInicio: Date | null;
    dataFim: Date;
    horaFim: Date | null;
    diaTodo: boolean;
    recorrencia: number | null;
    recorrenciaDescricao: string | null;
    recorrenciaFim: Date | null;
    recorrenciaReferencia: string | null;
    enderecoLocal: string | null;
    modalidade: number | null;
    modalidadeDescricao: string | null;
    alerta: number;
    tipoAlerta: number;
    tipoAlertaDescricao: string;
    observacao: string;
    tipo: number | null;
    caso: EventoCasoDto | null;
    atendimento: EventoAtendimentoDto | null;
    responsavelId: string;
    responsavel: string;
}

export interface EventoCasoDto extends EntityDto {
    processo: boolean;
    titulo: string;
}

export interface EventoAtendimentoDto extends EntityDto {
    assunto: string;
}

export interface AudienciaDto extends EntityDto {
    titulo: string;
    data: Date;
    horaInicio: Date;
    horaFim: Date;
    alerta: number;
    tipoAlerta: number;
    tipoAlertaDescricao: string;
    forum: string | null;
    sala: string | null;
    enderecoLocal: string | null;
    modalidade: number | null;
    modalidadeDescricao: string | null;
    observacao: string;
    caso: AudienciaCasoDto;
    responsavelId: string;
    responsavel: string;
}

export interface AudienciaCasoDto extends EntityDto {
    processo: boolean;
    titulo: string;
}