using CEmestre.Core.Domain;

namespace CEmestre.Core.Tests.Domain;

/// <summary>Verifica además que InternalsVisibleTo funciona (DomainGuard es internal).</summary>
[TestClass]
public sealed class DomainGuardTests
{
    [TestMethod]
    public void TestsPuedenVerTiposInternal()
    {
        IReadOnlyList<string> copy = DomainGuard.CopyWithoutNulls<string>(["a", "b"], "p");
        Assert.HasCount(2, copy);
    }
}
