using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

[TestClass]
public sealed class RejectionReasonTests
{
    [TestMethod]
    public void BalanceSoloLlenaCarrera()
    {
        var r = RejectionReason.ForCareerBalance("computadores");

        Assert.AreEqual(RejectionKind.CareerBalance, r.Kind);
        Assert.AreEqual("computadores", r.Career);
        Assert.IsNull(r.Area);
        Assert.IsNull(r.CourseA);
        Assert.IsNull(r.CourseB);
    }

    [TestMethod]
    public void LimiteAreaSoloLlenaArea()
    {
        var r = RejectionReason.ForAreaLimit("optativas");

        Assert.AreEqual(RejectionKind.AreaLimit, r.Kind);
        Assert.AreEqual("optativas", r.Area);
        Assert.IsNull(r.Career);
        Assert.IsNull(r.CourseA);
        Assert.IsNull(r.CourseB);
    }

    [TestMethod]
    public void IncompatibilidadSoloLlenaLosDosCursos()
    {
        var r = RejectionReason.ForIncompatibility("SE1221", "SE1222");

        Assert.AreEqual(RejectionKind.Incompatibility, r.Kind);
        Assert.AreEqual("SE1221", r.CourseA);
        Assert.AreEqual("SE1222", r.CourseB);
        Assert.IsNull(r.Career);
        Assert.IsNull(r.Area);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("  ")]
    public void RechazaDatosEnBlanco(string? value)
    {
        Assert.Throws<ArgumentException>(() => RejectionReason.ForCareerBalance(value!));
        Assert.Throws<ArgumentException>(() => RejectionReason.ForAreaLimit(value!));
        Assert.Throws<ArgumentException>(() => RejectionReason.ForIncompatibility(value!, "SE1222"));
        Assert.Throws<ArgumentException>(() => RejectionReason.ForIncompatibility("SE1221", value!));
    }
}
