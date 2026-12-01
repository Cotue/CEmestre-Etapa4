using CEmestre.Core.IO;

namespace CEmestre.Core.Tests.IO;

[TestClass]
public sealed class DataLoadExceptionTests
{
    [TestMethod]
    public void GuardaCodigoRutaMensajeYCausa()
    {
        var inner = new FormatException("x");
        var ex = new DataLoadException(DataLoadException.Schema, "data/salida.json", "schemaVersion no soportada", inner);

        Assert.AreEqual("E4_SCHEMA", ex.Code);
        Assert.AreEqual("data/salida.json", ex.FilePath);
        Assert.AreEqual("schemaVersion no soportada", ex.Message);
        Assert.AreSame(inner, ex.InnerException);
    }

    [TestMethod]
    public void CausaEsOpcional()
    {
        var ex = new DataLoadException(DataLoadException.InputIo, "no-existe.json", "Archivo inexistente");
        Assert.AreEqual("E4_INPUT_IO", ex.Code);
        Assert.IsNull(ex.InnerException);
    }

    [TestMethod]
    public void RechazaCodigoORutaEnBlanco()
    {
        Assert.Throws<ArgumentException>(() => new DataLoadException(" ", "a.json", "m"));
        Assert.Throws<ArgumentException>(() => new DataLoadException("E4_SCHEMA", "", "m"));
    }
}
