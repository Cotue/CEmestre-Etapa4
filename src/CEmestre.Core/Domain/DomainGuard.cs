namespace CEmestre.Core.Domain;

/// <summary>Validaciones compartidas del dominio. Interno: no forma parte de la API pública.</summary>
internal static class DomainGuard
{
    /// <summary>Copia defensiva: rechaza lista o elementos null y devuelve un wrapper de solo lectura.</summary>
    public static IReadOnlyList<T> CopyWithoutNulls<T>(IReadOnlyList<T> source, string paramName) where T : class
    {
        ArgumentNullException.ThrowIfNull(source, paramName);
        T[] copy = source.ToArray();
        for (int i = 0; i < copy.Length; i++)
        {
            if (copy[i] is null)
                throw new ArgumentException($"El elemento en la posición {i} es null.", paramName);
        }
        return Array.AsReadOnly(copy);
    }
}
