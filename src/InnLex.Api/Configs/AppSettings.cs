namespace InnLex.Api.Configs
{
    public class AppSettings
    {
        public string Secret { get; set; } = string.Empty;
        public int AccessTokenExpiracaoMinutos { get; set; }
        public int RefreshTokenExpiracaoMinutos { get; set; }
        public string Emissor { get; set; } = string.Empty;
        public string ValidoEm { get; set; } = string.Empty;
    }
}
