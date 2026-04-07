namespace AuthComponent.Core.Clases.Helpers
{
    public static class StringExtensions
    {
        public static string MaskEmail(this string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return string.Empty;

            var splitIndex = email.IndexOf('@');

            if (splitIndex <= 0)
                return email;

            var localPart = email.Substring(0, splitIndex);
            var domainPart = email.Substring(splitIndex); 

            if (localPart.Length <= 3)
            {
                return $"{localPart[0]}....{domainPart}";
            }

            var visiblePart = localPart.Substring(0, 3);

            return $"{visiblePart}....{domainPart}";
        }
    }
}