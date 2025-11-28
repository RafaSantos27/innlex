export interface EntityDto {
  id: string;
}

export interface EntityFullDto {
  id: string;
  criadoEm: Date;
  criadoPorId: string;
  criadoPor: string;
  alteradoEm: Date | null;
  alteradoPorId: string | null;
  alteradoPor: string | null;
}