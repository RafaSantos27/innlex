import { ColorScheme } from "../types/color-scheme.type";
import { MenuColorScheme } from "../types/menu-color-scheme.type";
import { MenuMode } from "../types/menu-mode.type";

export interface AppConfig {
  inputStyle: string;
  colorScheme: ColorScheme;
  theme: string;
  ripple: boolean;
  menuMode: MenuMode;
  scale: number;
  menuTheme: MenuColorScheme;
}