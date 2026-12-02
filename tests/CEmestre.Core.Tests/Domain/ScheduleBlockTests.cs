using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

[TestClass]
public sealed class ScheduleBlockTests
{
    [TestMethod]
    public void ConstructorGuardaValoresYCalculaDuracion()
    {
        // CE1101 G1: jueves 07:30–09:20
        var block = new ScheduleBlock(WeekDay.Thursday, 450, 560);

        Assert.AreEqual(WeekDay.Thursday, block.Day);
        Assert.AreEqual(450, block.StartMinute);
        Assert.AreEqual(560, block.EndMinute);
        Assert.AreEqual(110, block.DurationMinutes);
    }

    [TestMethod]
    public void AceptaExtremosDelDia()
    {
        var block = new ScheduleBlock(WeekDay.Monday, 0, 1439);
        Assert.AreEqual(1439, block.DurationMinutes);
    }

    [TestMethod]
    public void AceptaSabadoYMadrugada()
    {
        // 00:30–02:20, el caso más temprano visto en el catálogo real
        var block = new ScheduleBlock(WeekDay.Saturday, 30, 140);
        Assert.AreEqual(WeekDay.Saturday, block.Day);
        Assert.AreEqual(110, block.DurationMinutes);
    }

    [TestMethod]
    [DataRow(-1, 60)]     // inicio negativo
    [DataRow(1440, 1441)] // inicio fuera del día
    [DataRow(600, 600)]   // inicio igual a fin
    [DataRow(600, 540)]   // invertido
    [DataRow(600, 1440)]  // fin = 24:00 no permitido
    public void RechazaIntervalosInvalidos(int start, int end)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new ScheduleBlock(WeekDay.Monday, start, end));
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(6)]
    public void RechazaDiaNoDefinido(int rawDay)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new ScheduleBlock((WeekDay)rawDay, 450, 560));
    }
}
