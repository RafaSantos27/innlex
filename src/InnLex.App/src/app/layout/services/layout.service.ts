import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import { AppConfig } from '../models/app-config.model';
import { environment } from '../../../environments/environment';
import { ColorScheme } from '../types/color-scheme.type';
import { MenuColorScheme } from '../types/menu-color-scheme.type';
import { ThemeItem } from '../models/theme-item';
import { LayoutState } from '../models/layout-state.model';

const LAYOUTCONFIG_KEY: string = 'LAYOUTCONFIG';
const LAYOUTSTATE_KEY: string = 'LAYOUTSTATE';

export const THEMELIST: ThemeItem[] = [
  { name: 'blue', color: '#235ba4' },
  { name: 'indigo', color: '#6366F1' },
  { name: 'purple', color: '#8B5CF6' },
  { name: 'teal', color: '#14B8A6' },
  { name: 'cyan', color: '#06b6d4' },
  { name: 'green', color: '#10b981' },
  { name: 'orange', color: '#f59e0b' },
  { name: 'pink', color: '#d946ef' },
];

export const SCALES: number[] = [12, 13, 14, 15, 16];

const CONFIG: AppConfig = {
  ripple: false,
  inputStyle: 'outlined',
  menuMode: 'static',
  colorScheme: 'light',
  theme: 'blue',
  scale: 14,
  menuTheme: 'colorScheme',
};

const STATE: LayoutState = {
  staticMenuDesktopInactive: false,
  overlayMenuActive: false,
  profileSidebarVisible: false,
  configSidebarVisible: false,
  staticMenuMobileActive: false,
  menuHoverActive: false,
  sidebarActive: false,
  anchored: false,
};

@Injectable({
  providedIn: 'root',
})
export class LayoutService {
  config: AppConfig = CONFIG;

  state: LayoutState = STATE;

  private configUpdate = new Subject<AppConfig>();

  private stateUpdate = new Subject<LayoutState>();

  private overlayOpen = new Subject<any>();

  configUpdate$ = this.configUpdate.asObservable();

  stateUpdate$ = this.stateUpdate.asObservable();

  overlayOpen$ = this.overlayOpen.asObservable();

  onMenuToggle(load: boolean = false) {
    if (this.isOverlay()) {
      this.state.overlayMenuActive = !this.state.overlayMenuActive;

      if (this.state.overlayMenuActive) {
        this.overlayOpen.next(null);
      }
    }

    if (this.isDesktop()) {
      this.state.staticMenuDesktopInactive = !load
        ? !this.state.staticMenuDesktopInactive
        : this.state.staticMenuDesktopInactive;
    } else {
      this.state.staticMenuMobileActive = !load
        ? !this.state.staticMenuMobileActive
        : this.state.staticMenuMobileActive;

      if (this.state.staticMenuMobileActive) {
        this.overlayOpen.next(null);
      }
    }
  }

  onOverlaySubmenuOpen() {
    this.overlayOpen.next(null);
  }

  showProfileSidebar() {
    this.state.profileSidebarVisible = true;
  }

  showConfigSidebar() {
    this.state.configSidebarVisible = true;
  }

  isOverlay() {
    return this.config.menuMode === 'overlay';
  }

  isDesktop() {
    return window.innerWidth > 991;
  }

  isSlim() {
    return this.config.menuMode === 'slim';
  }

  isSlimPlus() {
    return this.config.menuMode === 'slim-plus';
  }

  isHorizontal() {
    return this.config.menuMode === 'horizontal';
  }

  isMobile() {
    return !this.isDesktop();
  }

  onConfigUpdate() {
    this.config = this.config ?? CONFIG;

    this.configUpdate.next(this.config);

    localStorage.setItem(
      `${environment.storagePrefix}${LAYOUTCONFIG_KEY}`,
      JSON.stringify(this.config)
    );
  }

  onStateUpdate() {
    this.state = this.state ?? STATE;

    this.stateUpdate.next(this.state);

    localStorage.setItem(
      `${environment.storagePrefix}${LAYOUTSTATE_KEY}`,
      JSON.stringify(this.state)
    );
  }

  loadConfig() {
    const data: string | null = localStorage.getItem(
      `${environment.storagePrefix}${LAYOUTCONFIG_KEY}`
    );

    if (data === null) this.onConfigUpdate();

    try {
      this.config = JSON.parse(data!);

      if (THEMELIST.find((x) => x.name === this.config.theme) === undefined)
        this.config.theme = environment.defaultTheme;

      if (SCALES.find((x) => x === this.config.scale) === undefined)
        this.config.scale = environment.defaultScale;

      this.changeTheme(this.config.theme, this.config.colorScheme, true);
      this.applyScale(this.config.scale);
    } catch {
      this.onConfigUpdate();
    }
  }

  loadState() {
    const data: string | null = localStorage.getItem(
      `${environment.storagePrefix}${LAYOUTSTATE_KEY}`
    );

    if (data !== null) {
      try {
        this.state = JSON.parse(data!);
        this.onMenuToggle(true);
      } catch {
        this.onStateUpdate();
      }
    } else this.onStateUpdate();
  }

  changeTheme(theme: string, colorScheme: ColorScheme, load: boolean = false) {
    const themeLink = <HTMLLinkElement>document.getElementById('theme-link');

    const themeLinkHref = themeLink
      .getAttribute('href')!
      .replace(!load ? this.config.theme : environment.defaultTheme, theme);

    const currentColorScheme = `theme-${
      !load ? this.config.colorScheme : environment.defaultColorScheme
    }`;
    const newColorScheme = `theme-${colorScheme}`;

    const newHref = themeLinkHref!.replace(currentColorScheme, newColorScheme);

    this.replaceThemeLink(newHref, () => {
      this.config.theme = theme;
      this.config.colorScheme = colorScheme;
      this.onConfigUpdate();
    });
  }

  replaceThemeLink(href: string, onComplete: Function) {
    const id = 'theme-link';
    const themeLink = <HTMLLinkElement>document.getElementById(id);
    const cloneLinkElement = <HTMLLinkElement>themeLink.cloneNode(true);

    cloneLinkElement.setAttribute('href', href);
    cloneLinkElement.setAttribute('id', id + '-clone');

    themeLink.parentNode!.insertBefore(cloneLinkElement, themeLink.nextSibling);

    cloneLinkElement.addEventListener('load', () => {
      themeLink.remove();
      cloneLinkElement.setAttribute('id', id);
      onComplete();
    });
  }

  applyScale(scale: number) {
    document.documentElement.style.fontSize = scale + 'px';
    this.config.scale = scale;
    this.onConfigUpdate();
  }

  changeMenuTheme(menuTheme: MenuColorScheme) {
    this.config.menuTheme = menuTheme;
    this.onConfigUpdate();
  }
}
