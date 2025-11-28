import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { MenuItem } from 'primeng/api';
import { MenuitemComponent } from './menu-item.component';

@Component({
  selector: 'app-menu',
  standalone: true,
  imports: [CommonModule, MenuitemComponent],
  templateUrl: 'menu.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MenuComponent implements OnInit {
  model: MenuItem[] = [];

  ngOnInit() {
    this.model = [
      {
        label: 'Dashboards',
        items: [
          {
            label: 'Home',
            icon: 'fa-solid fa-house',
            routerLink: ['/'],
          },
        ],
      },
      {
        label: 'Cadastros',
        items: [
          {
            label: 'Contatos',
            icon: 'fa-solid fa-users',
            routerLink: ['/contatos'],
          },
          {
            label: 'Agenda',
            icon: 'fa-solid fa-calendar',
            routerLink: ['/agenda'],
          },
          {
            label: 'Atendimentos',
            icon: 'fa-solid fa-comments',
            routerLink: ['/atendimentos'],
          },
          {
            label: 'Casos e Processos',
            icon: 'fa-solid fa-gavel',
            routerLink: ['/casos-processos'],
          },
          {
            label: 'Financeiro',
            icon: 'fa-solid fa-money-bill',
            routerLink: ['/financeiro'],
          },
        ],
      },
      {
        label: 'Sistema',
        items: [
          {
            label: 'Configurações',
            icon: 'fa-solid fa-cog',
            routerLink: ['/configuracoes'],
          },
        ],
      },
    ];
  }
}
