namespace DotNet10Presentation.Extensions;

public static class StringExtensions
{
    extension(string value)
    {
        public bool IsEmail =>
            !string.IsNullOrEmpty(value) &&
            value.Contains('@') &&
            value.IndexOf('.') > value.IndexOf('@');
    }
}