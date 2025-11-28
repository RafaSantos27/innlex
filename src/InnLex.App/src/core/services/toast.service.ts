import { Injectable, inject } from '@angular/core';
import { MessageService } from 'primeng/api';

@Injectable({
    providedIn: 'root',
})
export class ToastService {

    private messageService = inject(MessageService);

    public Success(message: string) {
        this.messageService.add({
            severity: 'success',
            summary: 'Sucesso',
            detail: message,
            key: 'bc',
        });
    }

    public Information(message: string) {
        this.messageService.add({
            severity: 'info',
            summary: 'Informação',
            detail: message,
        });
    }

    public Warning(message: string) {
        this.messageService.add({
            severity: 'warn',
            summary: 'Atenção',
            detail: message,
        });
    }

    public Error(message: string) {
        this.messageService.add({
            severity: 'error',
            summary: 'Erro',
            detail: message,
        });
    }
}
