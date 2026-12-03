using CEmestre.Core.Application;
using CEmestre.Core.IO;
using CEmestre.Core.Ordering;

namespace CEmestre.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        ICombinationSource source = new JsonFilesCombinationAdapter();
        IReadOnlyList<IOrderingCriterion> criteria =
        [
            new FewerDaysCriterion(),
            new FewerGapsCriterion(),
            new EarlierAverageStartCriterion(),
            new ShorterLongestDayCriterion()
        ];

        var session = new ExplorerSession(criteria[0]);
        using var form = new MainForm(source, session, criteria);

        System.Windows.Forms.Application.Run(form);
    }
}