import { AutocompleteViewModel } from '../../../../core/models/autocomplete-viewmodel';

export interface AddTarefaViewModel {
  descricao: string;
  data: Date;
  tipo: number | null;
  prioridade: number;
  recorrencia: number | null;
  recorrenciaFim: string | null;
  casoAtendimento: AutocompleteViewModel | null;
  responsavel: string;
}

export interface UpdateTarefaViewModel extends AddTarefaViewModel {
  id: string;
}

export interface AddPrazoViewModel {
  titulo: string;
  dataLimite: Date;
  alerta: number;
  tipoAlerta: number;
  observacao: string;
  caso: AutocompleteViewModel;
  responsavel: string;
}

export interface UpdatePrazoViewModel extends AddPrazoViewModel {
  id: string;
}

export interface AddEventoViewModel {
  titulo: string;
  dataInicio: Date;
  horaInicio: Date | null;
  dataFim: Date;
  horaFim: Date | null;
  diaTodo: boolean;
  recorrencia: number | null;
  recorrenciaFim: Date | null;
  enderecoLocal: string | null;
  modalidade: number | null;
  alerta: number;
  tipoAlerta: number;
  observacao: string;
  tipo: number;
  casoAtendimento: AutocompleteViewModel | null;
  responsavel: string;
}

export interface UpdateEventoViewModel extends AddEventoViewModel {
  id: string;
}

export interface AddAudienciaViewModel {
  titulo: string;
  data: Date;
  horaInicio: Date;
  horaFim: Date;
  alerta: number;
  tipoAlerta: number;
  forum: string | null;
  sala: string | null;
  enderecoLocal: string | null;
  modalidade: number | null;
  observacao: string;
  caso: AutocompleteViewModel | null;
  responsavel: string;
}

export interface UpdateAudienciaViewModel extends AddAudienciaViewModel {
  id: string;
}

export interface AlterarDatasViewModel {
  id: string;
  dataInicio: Date;
  horaInicio: Date;
  dataFim: Date;
  horaFim: Date;
  diaTodo: boolean;
}
