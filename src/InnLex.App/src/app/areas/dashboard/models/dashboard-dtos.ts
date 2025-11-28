/**
 * DTO com dados gerais do dashboard
 */
export interface DashboardGeralDTO {
  metricas: MetricasPrincipaisDTO;
  casosPorStatus: CasosPorStatusDTO[];
  atendimentosPorPrioridade: AtendimentosPorPrioridadeDTO[];
  proximosCompromissos: ProximoCompromissoDTO[];
  evolucaoCasos: EvolucaoCasosDTO[];
  evolucaoAtendimentos: EvolucaoAtendimentosDTO[];
}

/**
 * DTO com métricas principais do sistema
 */
export interface MetricasPrincipaisDTO {
  totalCasosAtivos: number;
  totalCasosConcluidos: number;
  totalAtendimentosMes: number;
  totalAtendimentosPendentes: number;
  totalCompromissosHoje: number;
  totalCompromissosSemana: number;
  totalClientesAtivos: number;
  totalPrazosVencendoSemana: number;
}

/**
 * DTO para casos agrupados por status
 */
export interface CasosPorStatusDTO {
  status: string;
  quantidade: number;
  percentual: number;
}

/**
 * DTO para atendimentos agrupados por prioridade
 */
export interface AtendimentosPorPrioridadeDTO {
  prioridade: string;
  quantidade: number;
  percentual: number;
}

/**
 * DTO para próximos compromissos da agenda
 */
export interface ProximoCompromissoDTO {
  id: string;
  tipo: string;
  titulo: string;
  dataHora: Date;
  caso?: string;
  local?: string;
}

/**
 * DTO para evolução de casos por período
 */
export interface EvolucaoCasosDTO {
  periodo: string;
  casosNovos: number;
  casosConcluidos: number;
  casosAtivos: number;
}

/**
 * DTO para evolução de atendimentos por período
 */
export interface EvolucaoAtendimentosDTO {
  periodo: string;
  realizados: number;
  agendados: number;
  cancelados: number;
}

