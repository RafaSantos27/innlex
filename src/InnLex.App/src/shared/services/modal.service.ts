import { Injectable } from '@angular/core';
import { DialogService, DynamicDialogRef } from 'primeng/dynamicdialog';
import { Observable } from 'rxjs';
import { AudienciaFormComponent } from '../../app/areas/agenda/components/audiencia-form/audiencia-form.component';
import { AudienciaViewComponent } from '../../app/areas/agenda/components/audiencia-view/audiencia-view.component';
import { EventoFormComponent } from '../../app/areas/agenda/components/evento-form/evento-form.component';
import { EventoViewComponent } from '../../app/areas/agenda/components/evento-view/evento-view.component';
import { PrazoFormComponent } from '../../app/areas/agenda/components/prazo-form/prazo-form.component';
import { PrazoViewComponent } from '../../app/areas/agenda/components/prazo-view/prazo-view.component';
import { TarefaFormComponent } from '../../app/areas/agenda/components/tarefa-form/tarefa-form.component';
import { TarefaViewComponent } from '../../app/areas/agenda/components/tarefa-view/tarefa-view.component';
import { PessoaFormModalComponent } from '../../app/areas/pessoa/components/pessoa-form-modal/pessoa-form-modal.component';
import { PessoaPreviewComponent } from '../../app/areas/pessoa/components/pessoa-preview/pessoa-preview.component';
import { PessoaDto } from '../../app/areas/pessoa/models/pessoa-dtos';
import { FormActionEnum } from '../../core/enums/form-action.enum';

@Injectable({
  providedIn: 'root',
})
export class ModalService {
  constructor(private dialogService: DialogService) {}

  pessoaPreview(id: string) {
    this.dialogService.open(PessoaPreviewComponent, {
      header: 'Cliente',
      width: '50%',
      data: id,
    });
  }

  pessoaForm(
    id: string | null,
    nome: string | null
  ): Observable<PessoaDto | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(PessoaFormModalComponent, {
      header: ((id ?? '') != '' ? 'Editar' : 'Incluir') + ' Contato',
      width: '90%',
      data: {
        id,
        nome,
        action: (id ?? '') != '' ? FormActionEnum.Edit : FormActionEnum.Create,
      },
    });

    return ref.onClose;
  }

  tarefaForm(
    id: string | null = null,
    data: Date | null = null
  ): Observable<string | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(TarefaFormComponent, {
      header: `${id == null ? 'Incluir' : 'Editar'} Tarefa`,
      width: '50%',
      data: { id, data },
    });

    return ref.onClose;
  }

  tarefaView(id: string): Observable<any | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(TarefaViewComponent, {
      header: 'Visualizar Tarefa',
      width: '50%',
      data: id,
    });

    return ref.onClose;
  }

  prazoForm(
    id: string | null = null,
    data: Date | null = null
  ): Observable<string | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(PrazoFormComponent, {
      header: `${id == null ? 'Incluir' : 'Editar'} Prazo`,
      width: '50%',
      data: { id, data },
    });

    return ref.onClose;
  }

  prazoView(id: string): Observable<any | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(PrazoViewComponent, {
      header: 'Visualizar Prazo',
      width: '50%',
      data: id,
    });

    return ref.onClose;
  }

  eventoForm(
    id: string | null = null,
    inicio: Date | null = null,
    fim: Date | null = null,
    diaTodo: boolean = false
  ): Observable<string | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(EventoFormComponent, {
      header: `${id == null ? "Incluir" : "Editar"} Evento`,
      width: '50%',
      data: { id, inicio, fim, diaTodo },
    });

    return ref.onClose;
  }

  eventoView(id: string): Observable<any | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(EventoViewComponent, {
      header: 'Visualizar Evento',
      width: '50%',
      data: id,
    });

    return ref.onClose;
  }

  audienciaForm(
    id: string | null,
    data: Date | null = null
  ): Observable<string | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(AudienciaFormComponent, {
      header: `${id == null ? "Incluir" : "Editar"} Audiência`,
      width: '50%',
      data: { id, data },
    });

    return ref.onClose;
  }

  audienciaView(id: string): Observable<any | null> {
    let ref: DynamicDialogRef | undefined;

    ref = this.dialogService.open(AudienciaViewComponent, {
      header: 'Visualizar Audiência',
      width: '50%',
      data: id,
    });

    return ref.onClose;
  }
}
