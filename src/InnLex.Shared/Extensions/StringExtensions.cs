using InnLex.Shared.Helpers;

namespace InnLex.Shared.Extensions
{
    public static class StringExtensions
    {
        public static bool IsCpf(this string? str) => ValidationsHelper.IsCpf(str);

        public static bool IsCnpj(this string? str) => ValidationsHelper.IsCnpj(str);

        public static bool IsEmail(this string? str) => ValidationsHelper.IsEmail(str);

        public static string OnlyNumber(this string? str) => new((str ?? "").Where(x => char.IsDigit(x)).ToArray());

        public static string FirstCharToUpper(this string input)
        {
            return input switch
            {
                null => throw new ArgumentNullException(nameof(input)),
                "" => throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input)),
                _ => input.First().ToString().ToUpper() + input[1..],
            };
        }

        public static string FirstCharToLower(this string input)
        {
            return input switch
            {
                null => throw new ArgumentNullException(nameof(input)),
                "" => throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input)),
                _ => input.First().ToString().ToLower() + input[1..],
            };
        }
    }
}
