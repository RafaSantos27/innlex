import { Injectable } from '@angular/core';
import { AutocompleteDto } from '../../core/models/autocomplete-dto';

@Injectable({
  providedIn: 'root',
})
export class SharedDataService {
  constructor() {}

  private usuarioAtendimento: AutocompleteDto | null = null;

  setUsuarioAtendimento = (usuario: AutocompleteDto) =>
    (this.usuarioAtendimento = usuario);

  getUsuarioAtendimento() {
    const usuario = this.usuarioAtendimento;
    this.usuarioAtendimento = null;
    return usuario;
  }

  private usuarioCaso: AutocompleteDto | null = null;

  setUsuarioCaso = (usuario: AutocompleteDto) =>
    (this.usuarioCaso = usuario);

  getUsuarioCaso() {
    const usuario = this.usuarioCaso;
    this.usuarioCaso = null;
    return usuario;
  }
}
