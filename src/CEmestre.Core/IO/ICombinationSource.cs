using CEmestre.Core.Domain;

namespace CEmestre.Core.IO;

/// <summary>
/// Target del patrón Adapter: entrega el dataset de dominio a partir de las dos fuentes externas.
/// Implementación concreta: JsonFilesCombinationAdapter (KANE3-50).
/// </summary>
public interface ICombinationSource
{
    CombinationDataset Load(string catalogPath, string evaluationPath);
}
