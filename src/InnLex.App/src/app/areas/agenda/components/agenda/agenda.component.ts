import { CommonModule } from '@angular/common';
import { Component, inject, ViewChild } from '@angular/core';
import {
  FullCalendarComponent,
  FullCalendarModule,
} from '@fullcalendar/angular';
import {
  CalendarOptions,
  DateSelectArg,
  DateSpanApi,
  DatesSetArg,
  EventApi,
  EventClickArg,
  EventDropArg,
} from '@fullcalendar/core';
import { EventImpl } from '@fullcalendar/core/internal';
import ptLocale from '@fullcalendar/core/locales/pt-br';
import dayGridPlugin from '@fullcalendar/daygrid';
import interactionPlugin, {
  EventResizeDoneArg,
} from '@fullcalendar/interaction';
import listPlugin from '@fullcalendar/list';
import timeGridPlugin from '@fullcalendar/timegrid';
import moment from 'moment';
import { ConfirmationService, MenuItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { ContextMenu, ContextMenuModule } from 'primeng/contextmenu';
import { DialogService } from 'primeng/dynamicdialog';
import { MenuModule } from 'primeng/menu';
import { catchError, map, Observable, of } from 'rxjs';
import { StringHelper } from '../../../../../core/helpers/string.helpers';
import { LocalStorageService } from '../../../../../core/services/local-storage.service';
import { ToastService } from '../../../../../core/services/toast.service';
import { ModalService } from '../../../../../shared/services/modal.service';
import { AgendaDto } from '../../models/agenda-dto';
import { AlterarDatasViewModel } from '../../models/agenda-viemodels';
import { AgendaService } from '../../services/agenda.service';

@Component({
  selector: 'app-agenda',
  standalone: true,
  imports: [
    CommonModule,
    FullCalendarModule,
    ButtonModule,
    MenuModule,
    ContextMenuModule,
    ConfirmDialogModule,
  ],
  providers: [DialogService, ModalService, ConfirmationService],
  templateUrl: 'agenda.component.html',
})
export class AgendaComponent {
  sessionKey = StringHelper.getComponentName(AgendaComponent.name);
  sessionKeyDate =
    StringHelper.getComponentName(AgendaComponent.name) + '-DIA-INICIAL';

  protected service = inject(AgendaService);
  protected localStorageService = inject(LocalStorageService);
  protected modalService = inject(ModalService);
  protected confirmationService = inject(ConfirmationService);
  protected toastService = inject(ToastService);

  @ViewChild('calendar') calendarComponent!: FullCalendarComponent;

  events: AgendaDto[] = [];

  clickedEvent: any = null;

  today: string = '';

  calendarOptions: CalendarOptions = {
    initialView: 'dayGridMonth',
  };

  initialPayload: DatesSetArg | null = null;
  initialDate: string | null = null;
  currentPayload: DatesSetArg | undefined;

  showTarefa: boolean = false;
  showPrazo: boolean = false;
  showEvento: boolean = false;
  showAudiencia: boolean = false;

  changedEvent: any;

  items: MenuItem[] = [
    {
      label: 'Tarefa',
      command: () => this.tarefa(),
    },
    {
      label: 'Evento',
      command: () => this.evento(),
    },
    {
      label: 'Prazo',
      command: () => this.prazo(),
    },
    {
      label: 'Audiência',
      command: () => this.audiencia(),
    },
  ];

  @ViewChild('cm') contextMenu: ContextMenu | undefined;
  @ViewChild('cme') contextMenuAddEvent: ContextMenu | undefined;

  itemsContextMenu: MenuItem[] = [
    {
      label: 'Visualizar',
      icon: 'fa-solid fa-eye',
      command: () => this.contextMenuVisualizar(),
    },
    {
      label: 'Editar',
      icon: 'fa-solid fa-edit',
      command: () => this.contextMenuEditar(),
    },
    {
      label: 'Excluir',
      icon: 'fa-solid fa-trash',
      command: () => this.contextMenuExcluir(),
    },
  ];

  itemsContextMenuAddEvent: MenuItem[] = [
    {
      label: 'Tarefa',
      command: () => this.contextMenuIncluir('tarefa'),
    },
    {
      label: 'Evento',
      command: () => this.contextMenuIncluir('evento'),
    },
    {
      label: 'Prazo',
      command: () => this.contextMenuIncluir('prazo'),
    },
    {
      label: 'Audiência',
      command: () => this.contextMenuIncluir('audiencia'),
    },
  ];

  contextMenuEvent: EventApi | null = null;
  contextMenuDate: Date | null | undefined = null;

  constructor() {
    const payload = this.localStorageService.getItem(this.sessionKey);

    if (payload != null && payload != undefined) this.initialPayload = payload;

    const date = this.localStorageService.getItem(this.sessionKeyDate);

    if (date != null && date != undefined && date != '')
      this.initialDate = date;
  }

  ngOnInit() {
    this.today = this.currentDate();

    let initialDate = this.today;
    let initialView = 'dayGridMonth';

    if (this.initialPayload != null)
      initialView = this.initialPayload.view.type;

    if (this.initialDate != null) initialDate = this.initialDate;

    this.calendarOptions = {
      themeSystem: 'bootstrap',
      locale: ptLocale,
      plugins: [dayGridPlugin, timeGridPlugin, listPlugin, interactionPlugin],
      height: 720,
      initialDate: initialDate,
      initialView: initialView,
      headerToolbar: {
        left: 'prevYear,prev,next,nextYear,today',
        center: 'title',
        right: 'dayGridMonth,timeGridWeek,timeGridDay,listWeek',
      },
      titleFormat: { year: 'numeric', month: 'long', day: 'numeric' },
      editable: true,
      selectable: true,
      selectMirror: true,
      dayMaxEvents: true,
      eventClick: (e: EventClickArg) => this.onEventClick(e),
      select: (e: DateSelectArg) => this.onDateSelect(e),
      datesSet: (e: DatesSetArg) => this.loadData(e),
      dayCellDidMount: (info) => {
        info.el.addEventListener('contextmenu', (e: MouseEvent) => {
          e.preventDefault();
          this.contextMenuDate = info.date;
          this.contextMenuAddEvent?.show(e);
        });
      },
      eventDidMount: (info) => {
        info.el.addEventListener('contextmenu', (e: MouseEvent) => {
          e.preventDefault();
          this.contextMenuEvent = info.event;
          this.contextMenu?.show(e);
        });
      },
      eventDrop: (e: EventDropArg) => {
        const tipo = e.event.extendedProps['typeSchedule'];
        const id = e.event.extendedProps['object']['id'];

        this.alterarDatas(
          tipo,
          id,
          e.event.start!,
          e.event.end,
          e.event.allDay
        ).subscribe((data) => {
          if (!data) e.revert();
        });
      },
      eventResize: (e: EventResizeDoneArg) => {
        const tipo = e.event.extendedProps['typeSchedule'];
        const id = e.event.extendedProps['object']['id'];

        this.alterarDatas(
          tipo,
          id,
          e.event.start!,
          e.event.end,
          e.event.allDay
        ).subscribe((data) => {
          if (!data) e.revert();
        });
      },
      eventAllow: (dropInfo, draggedEvent) =>
        this.onEventAllow(dropInfo, draggedEvent),
    };
  }

  loadData(payload: DatesSetArg) {
    if (this.initialPayload != null) {
      payload = this.initialPayload;
      this.initialPayload = null;
    }

    this.localStorageService.setItem(this.sessionKey, payload);

    this.localStorageService.setItem(
      this.sessionKeyDate,
      moment(payload.view.currentStart).format('YYYY-MM-DD') ??
        this.currentDate()
    );

    this.currentPayload = payload;

    const scheduleColors: { [key: string]: string } = {
      prazo: '#c40000',
      tarefa: '#2563EB',
      evento: '#198900',
      audiencia: '#c1ab00',
    };

    this.service
      .list(
        moment(payload.start).startOf('month').format('YYYY-MM-DD'),
        moment(payload.end).endOf('month').format('YYYY-MM-DD')
      )
      .subscribe((events) => {
        events = events.map((event) => ({
          ...event,
          color: scheduleColors[event.typeSchedule],
          display: 'block',
        }));

        this.events = events;

        this.calendarOptions = {
          ...this.calendarOptions,
          ...{ events: events },
        };
      });
  }

  currentDate = (): string => moment().format('YYYY-MM-DD');

  onEventClick(e: any) {
    this.clickedEvent = e.event;
    let plainEvent = e.event.toPlainObject({
      collapseExtendedProps: true,
      collapseColor: true,
    });

    this.changedEvent = { ...plainEvent, ...this.clickedEvent };
    this.changedEvent.start = this.clickedEvent.start;
    this.changedEvent.end = this.clickedEvent.end
      ? this.clickedEvent.end
      : this.clickedEvent.start;

    const props = e.event._def.extendedProps;

    this.visualizar(props.typeSchedule, props.object);
  }

  onDateSelect(e: DateSelectArg) {
    this.evento(null, e.start, e.end, e.allDay);
  }

  onEventAllow(dropInfo: DateSpanApi, draggedEvent: EventImpl | null): boolean {
    if (
      draggedEvent?.extendedProps['typeSchedule'] == 'tarefa' &&
      !dropInfo.allDay
    )
      return false;

    if (
      draggedEvent?.extendedProps['typeSchedule'] == 'prazo' &&
      !dropInfo.allDay
    )
      return false;

    if (draggedEvent?.extendedProps['typeSchedule'] == 'audiencia') {
      if (dropInfo.allDay) return false;

      if (dropInfo?.start?.getDay() != dropInfo.end.getDay()) return false;
    }

    return true;
  }

  tarefa(id: string | null = null, data: Date | null = null) {
    this.modalService.tarefaForm(id, data).subscribe((atualizar) => {
      if (atualizar) this.loadData(this.currentPayload!);
    });
  }

  prazo(id: string | null = null, data: Date | null = null) {
    this.modalService.prazoForm(id, data).subscribe((atualizar) => {
      if (atualizar) this.loadData(this.currentPayload!);
    });
  }

  evento(
    id: string | null = null,
    inicio: Date | null = null,
    fim: Date | null = null,
    diaTodo: boolean = false
  ) {
    this.modalService
      .eventoForm(id, inicio, fim, diaTodo)
      .subscribe((atualizar) => {
        if (atualizar) this.loadData(this.currentPayload!);
      });
  }

  audiencia(id: string | null = null, data: Date | null = null) {
    this.modalService.audienciaForm(id, data).subscribe((atualizar) => {
      if (atualizar) this.loadData(this.currentPayload!);
    });
  }

  contextMenuVisualizar() {
    this.visualizar(
      this.contextMenuEvent?.extendedProps['typeSchedule'],
      this.contextMenuEvent?.extendedProps['object']
    );
  }

  contextMenuEditar() {
    const tipo = this.contextMenuEvent?.extendedProps['typeSchedule'];
    const id = this.contextMenuEvent?.extendedProps['object']['id'];

    switch (tipo) {
      case 'tarefa':
        this.tarefa(id, this.contextMenuDate);
        break;
      case 'prazo':
        this.prazo(id, this.contextMenuDate);
        break;
      case 'evento':
        this.evento(id, this.contextMenuDate, this.contextMenuDate, false);
        break;
      case 'audiencia':
        this.audiencia(id, this.contextMenuDate);
        break;
    }
  }

  contextMenuIncluir(tipo: string) {
    switch (tipo) {
      case 'tarefa':
        this.tarefa(null, this.contextMenuDate);
        break;
      case 'prazo':
        this.prazo(null, this.contextMenuDate);
        break;
      case 'evento':
        this.evento(null, this.contextMenuDate, this.contextMenuDate, false);
        break;
      case 'audiencia':
        this.audiencia(null, this.contextMenuDate);
        break;
    }
  }

  contextMenuExcluir() {
    const tipo = this.contextMenuEvent?.extendedProps['typeSchedule'];
    const id = this.contextMenuEvent?.extendedProps['object']['id'];

    this.confirmationService.confirm({
      message: `Confirma a exclusão ${this.tipoEventoNome(tipo, true)}`,
      header: 'Confirmação',
      icon: 'fa-solid fa-triangle-exclamation',
      rejectButtonStyleClass: 'p-button-text',
      accept: () => this.excluir(tipo, id),
      reject: () => {},
    });
  }

  visualizar(tipo: string, dados: any) {
    switch (tipo) {
      case 'tarefa':
        this.modalService.tarefaView(dados.id).subscribe(_ => this.loadData(this.currentPayload!));
        break;
      case 'prazo':
        this.modalService.prazoView(dados.id).subscribe(_ => this.loadData(this.currentPayload!));
        break;
      case 'evento':
        this.modalService.eventoView(dados.id).subscribe(_ => this.loadData(this.currentPayload!));
        break;
      case 'audiencia':
        this.modalService.audienciaView(dados.id).subscribe(_ => this.loadData(this.currentPayload!));
        break;
    }
  }

  excluir(tipo: string, id: string) {
    switch (tipo) {
      case 'tarefa':
        this.service.deleteTarefa(id).subscribe(() => {
          this.toastService.Success('Tarefa excluída com sucesso!');
          this.loadData(this.currentPayload!);
        });
        break;
      case 'prazo':
        this.service.deletePrazo(id).subscribe(() => {
          this.toastService.Success('Prazo excluído com sucesso!');
          this.loadData(this.currentPayload!);
        });
        break;
      case 'evento':
        this.service.deleteEvento(id).subscribe(() => {
          this.toastService.Success('Evento excluído com sucesso!');
          this.loadData(this.currentPayload!);
        });
        break;
      case 'audiencia':
        this.service.deleteAudiencia(id).subscribe(() => {
          this.toastService.Success('Audiência excluída com sucesso!');
          this.loadData(this.currentPayload!);
        });
        break;
    }
  }

  alterarDatas(
    tipo: string,
    id: string,
    inicio: Date,
    fim: Date | null = null,
    diaTodo: boolean
  ): Observable<boolean> {
    fim = fim ?? inicio;

    const viewModel: AlterarDatasViewModel = {
      id,
      dataInicio: inicio,
      horaInicio: inicio,
      dataFim: fim!,
      horaFim: fim!,
      diaTodo,
    };

    switch (tipo) {
      case 'tarefa':
        return this.service.updateTarefaAlterarDatas(viewModel).pipe(
          map(() => {
            this.toastService.Success('Tarefa atualizada com sucesso!');
            this.loadData(this.currentPayload!);
            return true;
          }),
          catchError(() => of(false))
        );
      case 'prazo':
        return this.service.updatePrazoAlterarDatas(viewModel).pipe(
          map(() => {
            this.toastService.Success('Prazo atualizado com sucesso!');
            this.loadData(this.currentPayload!);
            return true;
          }),
          catchError(() => of(false))
        );
      case 'evento':
        return this.service.updateEventoAlterarDatas(viewModel).pipe(
          map(() => {
            this.toastService.Success('Evento atualizado com sucesso!');
            this.loadData(this.currentPayload!);
            return true;
          }),
          catchError(() => of(false))
        );
      case 'audiencia':
        return this.service.updateAudienciaAlterarDatas(viewModel).pipe(
          map(() => {
            this.toastService.Success('Audiência atualizada com sucesso!');
            this.loadData(this.currentPayload!);
            return true;
          }),
          catchError(() => of(false))
        );
      default:
        return of(false);
    }
  }

  tipoEventoNome(tipo: string, prefixo: boolean = false): string {
    switch (tipo) {
      case 'evento':
        return `${prefixo ? 'do' : ''} Evento`;
      case 'prazo':
        return `${prefixo ? 'do' : ''} Prazo`;
      case 'audiencia':
        return `${prefixo ? 'da' : ''} Audiência`;
      case 'tarefa':
        return `${prefixo ? 'da' : ''} Tarefa`;
    }

    return '';
  }
}
