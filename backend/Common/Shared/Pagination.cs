namespace Common.Shared;

public static class Pagination
{
    public static void Validate(int page, int size)
    {
        if (page < 1 || size < 1 || size > 100 || (long)(page - 1) * size > int.MaxValue)
            throw new ArgumentException("La página debe ser positiva y el tamaño debe estar entre 1 y 100.");
    }
}
