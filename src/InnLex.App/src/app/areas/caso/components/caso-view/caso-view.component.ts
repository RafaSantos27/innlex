import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NgxMaskService } from 'ngx-mask';
import { SelectItem } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { TabViewModule } from 'primeng/tabview';

import { FieldsetModule } from 'primeng/fieldset';
import { PanelModule } from 'primeng/panel';
import { TooltipModule } from 'primeng/tooltip';
import { AutocompleteDto } from '../../../../../core/models/autocomplete-dto';
import { CasoDto } from '../../models/caso-dtos';
import { CasoFormEnum } from '../caso-form/caso-form.enum';
import { TagModule } from 'primeng/tag';

@Component({
  selector: 'app-caso-view',
  standalone: true,
  imports: [
    CommonModule,
    ButtonModule,
    TabViewModule,
    FieldsetModule,
    PanelModule,
    TooltipModule,
    TagModule
  ],
  templateUrl: 'caso-view.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CasoViewComponent implements OnInit {
  type: CasoFormEnum | undefined;
  caso: CasoDto | undefined;
  responsaveis: AutocompleteDto[] = [];
  instancias: SelectItem[] = [];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private mask: NgxMaskService
  ) {
    this.route.data.subscribe((routeData) => {
      this.type = routeData['type'] as CasoFormEnum;
      this.caso = routeData['preload']['caso'] as CasoDto;
      this.responsaveis = routeData['preload'][
        'responsaveis'
      ] as AutocompleteDto[];
      this.instancias = routeData['preload']['instancias'] as SelectItem[];
    });
  }

  ngOnInit(): void {}

  lista = () => this.router.navigate(['casos-processos']);

  editar = () =>
    this.router.navigate([
      `casos-processos/editar/${
        this.type == CasoFormEnum.Processo ? 'processo' : 'caso'
      }/${this.caso?.id}`,
    ]);
}
