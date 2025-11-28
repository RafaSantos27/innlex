namespace InnLex.Emails.ViewModels
{
    public abstract class BaseEmailViewModel
    {
        public string Template { get; set; } = string.Empty;

        public string Assunto { get; set; } = string.Empty;
    }
}
