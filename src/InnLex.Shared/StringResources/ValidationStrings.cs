namespace InnLex.Shared.StringResources
{
	public static class ValidationStrings
    {
        public const string NotNull = "O campo {0} deve ser informado";
        public static string NotNullProp => NotNull.Replace("0", "PropertyName");

        public const string MaximumLength = "O campo {0} deve ter no máximo {2} caracteres";
        public static string MaximumLengthProp => MaximumLength.Replace("0", "PropertyNmae").Replace("2", "MaxLength");
    }
}
