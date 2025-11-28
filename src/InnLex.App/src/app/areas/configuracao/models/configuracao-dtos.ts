import { EntityDto } from "../../../../core/models/entity-dto";

export interface ConfiguracaoDto extends EntityDto {
    smtpServidor: string;
    smtpPorta: number;
    smtpUsuario: string;
    smtpSenha: string;
    smtpSsl: boolean;
    fromNome: string;
    fromEmail: string;
    logo: string;
    nomeEmpresa: string;
    razaoSocial: string;
    cnpj: string;
    endereco: string;
    telefone: string;
    email: string;
    site: string;
    whatsapp: string;
}