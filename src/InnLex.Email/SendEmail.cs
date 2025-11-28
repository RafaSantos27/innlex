using InnLex.Emails.ViewModels;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using System.Text.RegularExpressions;
using System.Text;
using InnLex.Domain.Models.Configuracoes;
using InnLex.Data;

namespace InnLex.Emails
{
    public interface ISendEmail
    {
        SendEmail WithFrom(string email, string nome);

        SendEmail WithTo(string email);

        SendEmail WithAttachment(byte[] file, string name, string mediaType = "");

        SendEmail WithEmailRedefinirSenha(EmailRedefinirSenhaViewModel viewModel);

        string Error();

        bool Send();
    }

    public class SendEmail : ISendEmail
    {
        private readonly IEmailRender _renderer;
        private readonly ApplicationDbContext _context;

        private readonly List<Attachment> attachments;

        public SendEmail(
            IEmailRender renderer,
            ApplicationDbContext context)
        {
            _renderer = renderer;
            _context = context;

            WithEmailRender();
            WithConfiguration();

            attachments = new List<Attachment>();
        }

        private string smtpServidor = string.Empty;
        private int smtpPorta;
        private string smtpUsuario = string.Empty;
        private string smtpSenha = string.Empty;
        private bool smtpSsl;
        private string fromEmail = string.Empty;
        private string fromNome = string.Empty;
        private string toEmail = string.Empty;
        private string subject = string.Empty;
        private string htmlBody = string.Empty;
        private string textBody = string.Empty;
        private string logoEmail = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public SendEmail WithEmailRedefinirSenha(EmailRedefinirSenhaViewModel viewModel)
        {
            if (viewModel == null) throw new ArgumentException(null, nameof(viewModel));

            subject = viewModel.Assunto;

            const string view = "/Pages/Emails/RedefinirSenha";

            htmlBody = _renderer.RenderViewToStringAsync($"{view}Html.cshtml", viewModel, logoEmail != null).Result;
            textBody = _renderer.RenderViewToStringAsync($"{view}Text.cshtml", viewModel, logoEmail != null).Result;

            return this;
        }

        private SendEmail WithEmailRender()
        {
            if (_renderer == null)
                throw new ArgumentException(null, nameof(_renderer));

            return this;
        }

        private SendEmail WithConfiguration()
        {
            Configuracao configuracao = _context.Configuracao.FirstOrDefault() ?? new();

            configuracao = configuracao ?? throw new ArgumentException(null, nameof(configuracao));

            smtpServidor = configuracao.SmtpServidor;
            smtpPorta = configuracao.SmtpPorta;
            smtpUsuario = configuracao.SmtpUsuario;
            smtpSenha = configuracao.SmtpSenha;
            smtpSsl = configuracao.SmtpSsl;
            fromEmail = configuracao.FromEmail;
            fromNome = configuracao.FromNome;

            if (configuracao.Logo != null && configuracao.Logo != "")
                logoEmail = configuracao.Logo;

            return this;
        }

        public SendEmail WithFrom(string email, string nome)
        {
            if (string.IsNullOrEmpty(email)) throw new ArgumentException(null, nameof(email));

            if (string.IsNullOrEmpty(nome)) throw new ArgumentException(null, nameof(nome));

            fromEmail = email;
            fromNome = nome;

            return this;
        }

        public SendEmail WithTo(string email)
        {
            if (string.IsNullOrEmpty(email)) throw new ArgumentException(null, nameof(email));

            toEmail = email;

            return this;
        }

        public SendEmail WithAttachment(byte[] file, string name, string mediaType = "")
        {
            var ms = new MemoryStream(file);

            var attachment = new Attachment(ms, name, mediaType)
            {
                ContentId = ContentId(name)
            };

            attachments.Add(attachment);

            return this;
        }

        public bool Send()
        {
            try
            {
                var from = new MailAddress(fromEmail, fromNome);
                var to = new MailAddress(toEmail);

                var message = new MailMessage(from, to)
                {
                    Subject = subject,
                    Body = textBody ?? htmlBody
                };

                if (htmlBody != null)
                    message.AlternateViews.Add(AlternateView.CreateAlternateViewFromString(htmlBody, Encoding.UTF8, MediaTypeNames.Text.Html));

                if (logoEmail != null && logoEmail != "")
                {
                    var bytes = Convert.FromBase64String(GetBase64(logoEmail));
                    var logo = new MemoryStream(bytes);

                    var attachment = new Attachment(logo, "logo")
                    {
                        ContentId = "logo"
                    };

                    message.Attachments.Add(attachment);
                }

                if (attachments.Count > 0)
                {
                    foreach (var a in attachments)
                    {
                        message.Attachments.Add(a);
                    }
                }

                using var smtp = new SmtpClient(smtpServidor, smtpPorta)
                {
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    EnableSsl = smtpSsl,
                    Credentials = new NetworkCredential(smtpUsuario, smtpSenha)
                };

                smtp.SendMailAsync(message).Wait();
            }
            catch
            {
                ErrorMessage = $"Não foi possível enviar o e-mail.";

                return false;
            }

            return true;
        }

        public string Error() => ErrorMessage;

        private static string GetBase64(string base64)
        {
            var index = base64.IndexOf("base64,") + 7;
            return base64[index..];
        }

        private static string ContentId(string name)
        {
            try
            {
                return Regex.Replace(name, @"[^\w\.@-]", "", RegexOptions.None) + new Random().Next(0, 9999).ToString();
            }
            catch
            {
                return new Random().Next(0, 9999).ToString();
            }
        }
    }
}
