import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ToastModule } from 'primeng/toast';
import { LoaderComponent } from '../../../../core/loader/component/loader.component';
import { LayoutService } from '../../services/layout.service';
import { ConfigurationComponent } from '../configuration/configuration.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    ConfigurationComponent,
    LoaderComponent,
    ToastModule,
  ],
  templateUrl: 'login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  valCheck: string[] = ['remember'];

  password!: string;

  constructor(public layoutService: LayoutService) {}
}
