namespace InnLex.Emails.ViewModels
{
    public class EmailRedefinirSenhaViewModel : BaseEmailViewModel
    {
        public string ButtonLink { get; set; }

        public EmailRedefinirSenhaViewModel(string assunto, string buttonLink)
        {
            Assunto = assunto;

            ButtonLink = buttonLink;
        }
    }
}
