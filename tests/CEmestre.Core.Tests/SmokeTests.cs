namespace CEmestre.Core.Tests;

[TestClass]
public sealed class SmokeTests
{
    [TestMethod]
    public void CoreEsAccesibleDesdeLasPruebas()
    {
        Assert.AreEqual("CEmestre.Core", CoreInfo.Name);
    }
}
