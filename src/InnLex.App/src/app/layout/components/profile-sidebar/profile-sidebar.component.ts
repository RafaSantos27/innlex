import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { SidebarModule } from 'primeng/sidebar';
import { Observable, Subscription } from 'rxjs';
import { DadosUsuarioDto } from '../../../../core/models/dados-usuario-dto';
import { AuthService } from '../../../../core/services/auth.service';
import { LayoutService } from '../../services/layout.service';

@Component({
  selector: 'app-profile-sidebar',
  standalone: true,
  imports: [CommonModule, SidebarModule],
  templateUrl: 'profile-sidebar.component.html',
})
export class ProfileSidebarComponent implements OnInit, OnDestroy {
  
  authenticatedUser$: Subscription = Subscription.EMPTY;
  authenticatedUser: DadosUsuarioDto | null = null;

  constructor(
    public layoutService: LayoutService,
    public authService: AuthService
  ) {
    
  }
  ngOnInit(): void {
    this.authenticatedUser$ = this.authService.authenticatedUser().subscribe(data => this.authenticatedUser = data);
  }

  get visible(): boolean {
    return this.layoutService.state.profileSidebarVisible;
  }

  set visible(_val: boolean) {
    this.layoutService.state.profileSidebarVisible = _val;
  }

  sair() {
    this.visible = false;
    this.authService.logout();
  }

  ngOnDestroy = (): void => this.authenticatedUser$.unsubscribe();
}
