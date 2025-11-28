import { ChangeDetectionStrategy, Component, Input } from '@angular/core';
import {
  LayoutService,
  SCALES,
  THEMELIST,
} from '../../services/layout.service';
import { MenuService } from '../../services/menu.service';
import { MenuMode } from '../../types/menu-mode.type';
import { ColorScheme } from '../../types/color-scheme.type';
import { MenuColorScheme } from '../../types/menu-color-scheme.type';
import { SidebarModule } from 'primeng/sidebar';
import { RadioButtonModule } from 'primeng/radiobutton';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'app-configuration',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    SidebarModule,
    RadioButtonModule,
    ButtonModule,
  ],
  templateUrl: './configuration.component.html',
  styleUrl: './configuration.component.scss',
})
export class ConfigurationComponent {
  @Input() minimal: boolean = false;

  @Input() buttonVisible: boolean = false;

  componentThemes: any[] = THEMELIST;

  scales: number[] = SCALES;

  constructor(
    public layoutService: LayoutService,
    public menuService: MenuService    
  ) {

  }

  get theme(): string {
    return this.layoutService.config.theme;
  }

  get visible(): boolean {
    return this.layoutService.state.configSidebarVisible;
  }

  set visible(_val: boolean) {
    this.layoutService.state.configSidebarVisible = _val;
  }

  get scale(): number {
    return this.layoutService.config.scale;
  }

  set scale(_val: number) {
    this.layoutService.config.scale = _val;
  }

  get menuMode(): MenuMode {
    return this.layoutService.config.menuMode;
  }

  set menuMode(_val: MenuMode) {
    this.layoutService.config.menuMode = _val;
    if (
      this.layoutService.isSlimPlus() ||
      this.layoutService.isSlim() ||
      this.layoutService.isHorizontal()
    ) {
      this.menuService.reset();
    }
  }

  get colorScheme(): ColorScheme {
    return this.layoutService.config.colorScheme;
  }

  set colorScheme(_val: ColorScheme) {
    this.layoutService.changeTheme(this.layoutService.config.theme, _val);
  }

  get inputStyle(): string {
    return this.layoutService.config.inputStyle;
  }

  set inputStyle(_val: string) {
    this.layoutService.config.inputStyle = _val;
  }

  get ripple(): boolean {
    return this.layoutService.config.ripple;
  }

  set ripple(_val: boolean) {
    this.layoutService.config.ripple = _val;
  }

  get menuTheme(): MenuColorScheme {
    return this.layoutService.config.menuTheme;
  }

  set menuTheme(_val: MenuColorScheme) {
    this.layoutService.changeMenuTheme(_val);
  }

  ngOnInit() {}

  onConfigButtonClick() {
    this.layoutService.showConfigSidebar();
  }

  changeTheme = (theme: string) =>
    this.layoutService.changeTheme(
      theme,
      this.layoutService.config.colorScheme
    );

  decrementScale() {
    this.scale--;
    this.applyScale();
  }

  incrementScale() {
    this.scale++;
    this.applyScale();
  }

  applyScale = () => this.layoutService.applyScale(this.scale);
}
