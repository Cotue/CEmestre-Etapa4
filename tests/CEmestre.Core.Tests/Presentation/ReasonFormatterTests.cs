using CEmestre.Core.Domain;
using CEmestre.Core.Presentation;

namespace CEmestre.Core.Tests.Presentation;

[TestClass]
public sealed class ReasonFormatterTests
{
    [TestMethod]
    public void FormateaLosTresTiposDeRechazoExactos()
    {
        var careerReason = RejectionReason.ForCareerBalance("computadores");
        var areaReason = RejectionReason.ForAreaLimit("ciencias básicas");
        var incompatibilityReason = RejectionReason.ForIncompatibility("CE1101", "MA1403");

        Assert.AreEqual("No cumple el balance de la carrera computadores.", ReasonFormatter.Format(careerReason));
        Assert.AreEqual("No cumple el límite del área ciencias básicas.", ReasonFormatter.Format(areaReason));
        Assert.AreEqual("Cursos incompatibles: CE1101 y MA1403.", ReasonFormatter.Format(incompatibilityReason));
    }

    [TestMethod]
    public void RechazaReasonNull()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => ReasonFormatter.Format(null!));
    }
}