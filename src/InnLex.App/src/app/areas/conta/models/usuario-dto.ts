import { EntityDTO } from '../../../../core/models/entity-dto';

export interface UsuarioDto extends EntityDTO {
  name: string;
  email: string;
}
