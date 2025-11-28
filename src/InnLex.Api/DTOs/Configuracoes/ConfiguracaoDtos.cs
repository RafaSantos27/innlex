using InnLex.Domain.Models.Configuracoes;

namespace InnLex.Api.Dtos.Configuracoes
{
    public class ConfiguracaoDto : EntityDto
    {
        public string SmtpServidor { get; set; } = string.Empty;    
        public int SmtpPorta { get; set; }
        public string SmtpUsuario { get; set; } = string.Empty;
        public string SmtpSenha { get; set; } = string.Empty;
        public bool SmtpSsl { get; set; }
        public string FromNome { get; set; } = string.Empty;    
        public string FromEmail { get; set; } = string.Empty;
        public string Logo { get; set; } = string.Empty;
        public string NomeEmpresa { get; set; } = string.Empty;
        public string RazaoSocial { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Site { get; set; } = string.Empty;
        public string Whatsapp { get; set; } = string.Empty;

        public static ConfiguracaoDto FromModel(Configuracao model)
        {
            model.DecryptSmtpPassword();

            return new()
            {
                SmtpServidor = model.SmtpServidor,
                SmtpPorta = model.SmtpPorta,
                SmtpUsuario = model.SmtpUsuario,
                SmtpSenha = model.SmtpSenha,
                SmtpSsl = model.SmtpSsl,
                FromNome = model.FromNome,
                FromEmail = model.FromEmail,
                NomeEmpresa = model.NomeEmpresa,
                RazaoSocial = model.RazaoSocial,
                Cnpj = model.Cnpj,
                Endereco = model.Endereco,
                Telefone = model.Telefone,
                Email = model.Email,
                Site = model.Site,
                Whatsapp = model.Whatsapp
            };
        }
    }
}
