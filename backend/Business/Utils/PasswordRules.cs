namespace Business.Utils;

public static class PasswordRules
{
    public static string Normalize(string? password, bool required)
    {
        var value = password?.Trim() ?? "";
        if (value.Length == 0 && !required)
            return "";
        if (value.Length < 6)
            throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");
        return value;
    }
}