namespace InnLex.Emails
{
    public interface IEmailRender
    {
        Task<string> RenderViewToStringAsync<TModel>(string viewName, TModel model, bool hasLogo = false);
    }
}
