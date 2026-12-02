using CEmestre.Core.Domain;
using CEmestre.Core.IO.Models;

namespace CEmestre.Core.Tests.IO;

[TestClass]
public sealed class EvaluationRowTests
{
    [TestMethod]
    public void SelectionPreservesExactMetadataAndZeroCredits()
    {
        var selection = new SelectionRow(" Ce01 ", 2, 0, " Carrera ", "Área_Ñ");
        Assert.AreEqual(" Ce01 ", selection.CourseCode);
        Assert.AreEqual(2, selection.GroupNumber);
        Assert.AreEqual(0, selection.Credits);
        Assert.AreEqual(" Carrera ", selection.Career);
        Assert.AreEqual("Área_Ñ", selection.Area);
    }

    [TestMethod]
    [DataRow(0, 1)]
    [DataRow(-1, 1)]
    [DataRow(1, -1)]
    public void SelectionRejectsInvalidNumbers(int group, int credits)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            new SelectionRow("C", group, credits, "career", "area"));
    }

    [TestMethod]
    public void SelectionRejectsBlankTexts()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new SelectionRow(" ", 1, 0, "c", "a"));
        Assert.ThrowsExactly<ArgumentException>(() => new SelectionRow("C", 1, 0, " ", "a"));
        Assert.ThrowsExactly<ArgumentException>(() => new SelectionRow("C", 1, 0, "c", " "));
    }

    [TestMethod]
    public void EvaluationCopiesSelectionsAndPreservesSuppliedResult()
    {
        var selection = new SelectionRow("C", 1, 3, "c", "a");
        var source = new List<SelectionRow> { selection };
        var reason = RejectionReason.ForAreaLimit("a");
        // El modelo conserva el total suministrado; el reader verifica la suma.
        var row = new EvaluationRow(source, 7, false, reason);
        source.Clear();
        Assert.HasCount(1, row.Selections);
        Assert.AreSame(selection, row.Selections[0]);
        Assert.AreEqual(7, row.TotalCredits);
        Assert.IsFalse(row.IsAccepted);
        Assert.AreSame(reason, row.Reason);
        Assert.ThrowsExactly<NotSupportedException>(() =>
            ((IList<SelectionRow>)row.Selections).Clear());
    }

    [TestMethod]
    public void EvaluationRejectsNullsAndContradictoryState()
    {
        var empty = Array.Empty<SelectionRow>();
        var reason = RejectionReason.ForCareerBalance("c");
        Assert.ThrowsExactly<ArgumentNullException>(() => new EvaluationRow(null!, 0, true, null));
        Assert.ThrowsExactly<ArgumentException>(() => new EvaluationRow(new SelectionRow[] { null! }, 0, true, null));
        Assert.ThrowsExactly<ArgumentException>(() => new EvaluationRow(empty, 0, true, reason));
        Assert.ThrowsExactly<ArgumentException>(() => new EvaluationRow(empty, 0, false, null));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new EvaluationRow(empty, -1, true, null));
    }

    [TestMethod]
    public void EvaluationAllowsEmptySelections()
    {
        var row = new EvaluationRow(Array.Empty<SelectionRow>(), 0, true, null);
        Assert.HasCount(0, row.Selections);
        Assert.IsTrue(row.IsAccepted);
        Assert.IsNull(row.Reason);
    }
}
