export interface AddAtendimentoViewModel {
  clientes: AddAtendimentoClienteViewModel[];
  assunto: string;
  anotacao: string;
  privado: boolean;
  prioridade: number;
  caso?: AddAtendimentoCasoViewModel;
}

export interface AddAtendimentoClienteViewModel {
  pessoaId: string | null;
  pessoa: string;
}

export interface AddAtendimentoCasoViewModel {
  casoId: string | null;
  titulo: string;
  pessoa: string;
}

export interface UpdateAtendimentoViewModel
  extends Omit<AddAtendimentoViewModel, 'clientes' | 'caso' | 'privado'> {
  id: string;
  clientes: UpdateAtendimentoClienteViewModel[];
  assunto: string;
  anotacao: string;
  privado: boolean | null;
  caso?: UpdateAtendimentoCasoViewModel;
}

export interface UpdateAtendimentoClienteViewModel
  extends AddAtendimentoClienteViewModel {}

export interface UpdateAtendimentoCasoViewModel
  extends AddAtendimentoClienteViewModel {
  id: string;
}
