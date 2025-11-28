import { AutocompleteViewModel } from "../../../../core/models/autocomplete-viewmodel";

export interface AddCasoViewModel {
  processo: boolean;
  pasta: string;
  clientes: AddCasoClienteViewModel[];
  envolvidos: AddCasoEnvolvidoViewModel[];
  titulo: string;
  descricao: string;
  observacao: string;
  tipoAcesso: number | null;
  responsavel: string;
  instancia: number | null;
  numero: string | null;
  juizo: number | null;
  vara: string | null;
  foro: string | null;
  acao: string | null;
  link: string | null;
  valorCausa: number | null;
  dataDistribuicao: Date | null;
  valorCondenacao: number | null;
}

export interface AddCasoClienteViewModel {
  pessoa: AutocompleteViewModel;
  qualificacao: AutocompleteViewModel | null;
}

export interface AddCasoEnvolvidoViewModel {
  pessoa: AutocompleteViewModel | null;
  qualificacao: AutocompleteViewModel | null;
}

export interface UpdateCasoViewModel extends AddCasoViewModel {
  id: string;
}
