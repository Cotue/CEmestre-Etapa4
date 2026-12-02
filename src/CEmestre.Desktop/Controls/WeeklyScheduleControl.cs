using CEmestre.Core.Domain;
using CEmestre.Core.Presentation;

namespace CEmestre.Desktop.Controls;

public partial class WeeklyScheduleControl : UserControl
{
    private const int TimeAxisWidth = 76;
    private const int HeaderHeight = 48;
    private const int MinimumLaneWidth = 240;
    private const int LaneMargin = 4;
    private static readonly string[] DayNames = ["LUN", "MAR", "MIÉ", "JUE", "VIE", "SÁB"];

    private readonly List<Control> dynamicControls = new();
    private readonly ToolTip blockToolTip = new();

    public WeeklyScheduleControl()
    {
        InitializeComponent();
        Disposed += (_, _) => blockToolTip.Dispose();
    }

    /// <summary>Representa todas las sesiones sin alterar minutos ni evaluaciones.</summary>
    public void ShowSchedule(IReadOnlyList<WeeklyBlock> blocks)
    {
        ArgumentNullException.ThrowIfNull(blocks);
        WeeklyBlock[] snapshot = blocks.ToArray();
        if (snapshot.Any(block => block is null))
            throw new ArgumentException("La colección contiene un bloque nulo.", nameof(blocks));

        // Los carriles separan visualmente intervalos del mismo día. No evalúan choques académicos.
        int[] laneCounts = new int[DayNames.Length];
        List<Placement> placements = AssignLanes(snapshot, laneCounts);
        int laneWidth = GetLaneWidth(snapshot);
        int blockWidth = laneWidth - 2 * LaneMargin;
        int[] dayEdges = new int[DayNames.Length + 1];
        dayEdges[0] = TimeAxisWidth;
        for (int day = 0; day < DayNames.Length; day++)
            dayEdges[day + 1] = checked(dayEdges[day] + Math.Max(1, laneCounts[day]) * laneWidth);

        int baseMinute = snapshot.Length == 0 ? 7 * 60 : snapshot.Min(b => b.StartMinute) / 60 * 60;
        int endMinute = snapshot.Length == 0 ? 18 * 60 : (snapshot.Max(b => b.EndMinute) + 59) / 60 * 60;
        int pixelsPerMinute = 1;
        var labels = new List<Label>(placements.Count);

        scrollPanel.SuspendLayout();
        scheduleCanvas.SuspendLayout();
        try
        {
            // Se mide el texto antes de fijar la escala común. Nunca se aumenta solo un bloque.
            foreach (Placement placement in placements)
            {
                Label label = CreateBlockLabel(placement, blockWidth);
                labels.Add(label);
                int availableWidth = blockWidth - label.Padding.Horizontal - 4;
                int measuredHeight = TextRenderer.MeasureText(label.Text, label.Font,
                    new Size(availableWidth, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height;
                int requiredHeight = Math.Max(label.GetPreferredSize(new Size(blockWidth, 0)).Height,
                    measuredHeight + label.Padding.Vertical + 4) + 4;
                int duration = placement.Block.EndMinute - placement.Block.StartMinute;
                pixelsPerMinute = Math.Max(pixelsPerMinute, (int)Math.Ceiling((double)requiredHeight / duration));
            }

            int bottom = MinuteToY(endMinute, baseMinute, pixelsPerMinute);
            int canvasWidth = checked(dayEdges[^1] + 12);
            int canvasHeight = checked(bottom + 28);

            ClearDynamicControls();
            scrollPanel.AutoScrollPosition = Point.Empty;
            scheduleCanvas.Location = Point.Empty;
            scheduleCanvas.Size = new Size(canvasWidth, canvasHeight);

            DrawAxes(dayEdges, baseMinute, endMinute, pixelsPerMinute, bottom);

            for (int i = 0; i < placements.Count; i++)
            {
                Placement placement = placements[i];
                WeeklyBlock block = placement.Block;
                Label label = labels[i];
                int x = dayEdges[(int)block.Day] + placement.Lane * laneWidth + LaneMargin;
                int top = MinuteToY(block.StartMinute, baseMinute, pixelsPerMinute);
                int end = MinuteToY(block.EndMinute, baseMinute, pixelsPerMinute);
                label.SetBounds(x, top, blockWidth, end - top);
                AddDynamic(label);
                label.BringToFront();
                blockToolTip.SetToolTip(label, label.AccessibleDescription);
            }

            if (snapshot.Length == 0)
            {
                var empty = new Label
                {
                    Name = "emptyScheduleLabel",
                    Text = "Sin sesiones para mostrar.",
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    AccessibleName = "Sin sesiones para mostrar",
                    Bounds = new Rectangle(TimeAxisWidth + 8, HeaderHeight + 8, laneWidth - 16, 42)
                };
                AddDynamic(empty);
                empty.BringToFront();
            }
        }
        finally
        {
            // Si falla una operación antes de incorporar un Label, no queda sin disponer.
            foreach (Label label in labels)
                if (label.Parent is null && !label.IsDisposed)
                    label.Dispose();
            scheduleCanvas.ResumeLayout(false);
            scrollPanel.ResumeLayout(true);
        }
    }

    private static List<Placement> AssignLanes(WeeklyBlock[] blocks, int[] laneCounts)
    {
        var placements = new List<Placement>(blocks.Length);
        var ordered = blocks.Select((block, index) => (Block: block, Index: index))
            .OrderBy(item => item.Block.Day)
            .ThenBy(item => item.Block.StartMinute)
            .ThenBy(item => item.Block.EndMinute);

        foreach (var day in ordered.GroupBy(item => item.Block.Day))
        {
            var laneEnds = new List<int>();
            foreach (var item in day)
            {
                int lane = laneEnds.FindIndex(end => end <= item.Block.StartMinute);
                if (lane < 0)
                {
                    lane = laneEnds.Count;
                    laneEnds.Add(item.Block.EndMinute);
                }
                else
                {
                    laneEnds[lane] = item.Block.EndMinute;
                }
                placements.Add(new Placement(item.Block, lane, item.Index));
            }
            laneCounts[(int)day.Key] = laneEnds.Count;
        }
        return placements;
    }

    private int GetLaneWidth(IEnumerable<WeeklyBlock> blocks)
    {
        int width = MinimumLaneWidth;
        foreach (WeeklyBlock block in blocks)
        {
            // Evita cortar una palabra o un código que no se pueda dividir normalmente.
            foreach (string word in BlockText(block).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                int measured = TextRenderer.MeasureText(word, scheduleCanvas.Font,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
                width = Math.Max(width, checked(measured + 32));
            }
        }
        return width;
    }

    private Label CreateBlockLabel(Placement placement, int width)
    {
        WeeklyBlock block = placement.Block;
        string text = BlockText(block);
        return new Label
        {
            Name = $"sessionBlock{placement.InputIndex + 1}",
            Tag = block,
            AutoSize = false,
            AutoEllipsis = false,
            UseMnemonic = false,
            UseCompatibleTextRendering = false,
            Font = scheduleCanvas.Font,
            Width = width,
            Padding = new Padding(6),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(219, 234, 254),
            ForeColor = Color.FromArgb(20, 35, 55),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = text,
            AccessibleName = $"{block.CourseCode}, {block.CourseName}, grupo {block.GroupNumber}",
            AccessibleDescription = $"{DayNames[(int)block.Day]}\r\n{text}"
        };
    }

    private void DrawAxes(int[] dayEdges, int baseMinute, int endMinute, int scale, int bottom)
    {
        for (int day = 0; day < DayNames.Length; day++)
        {
            var header = new Label
            {
                Name = $"dayHeader{day}",
                Text = DayNames[day],
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(235, 239, 245),
                ForeColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                Bounds = new Rectangle(dayEdges[day], 0, dayEdges[day + 1] - dayEdges[day], 28)
            };
            AddDynamic(header);
        }
        for (int day = 0; day < dayEdges.Length; day++)
            AddGridLine(new Rectangle(dayEdges[day], HeaderHeight, 1, bottom - HeaderHeight + 1));

        // Para escalas grandes aumenta la frecuencia de las marcas, sin alterar los minutos.
        int tick = new[] { 1, 5, 15, 30, 60 }.FirstOrDefault(step => step * (long)scale >= 36);
        if (tick == 0)
            tick = 60;
        for (int minute = baseMinute; minute <= endMinute; minute += tick)
        {
            int y = MinuteToY(minute, baseMinute, scale);
            AddGridLine(new Rectangle(TimeAxisWidth, y, dayEdges[^1] - TimeAxisWidth + 1, 1));
            var time = new Label
            {
                Name = $"timeLabel{minute}",
                Text = FormatMinute(minute),
                AutoSize = false,
                ForeColor = Color.Black,
                BackColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Bounds = new Rectangle(0, y - 10, TimeAxisWidth - 6, 20)
            };
            AddDynamic(time);
        }
    }

    private void AddGridLine(Rectangle bounds) => AddDynamic(new Panel
    {
        BackColor = Color.FromArgb(214, 220, 228),
        Bounds = bounds,
        TabStop = false
    });

    private void AddDynamic(Control control)
    {
        scheduleCanvas.Controls.Add(control);
        dynamicControls.Add(control);
    }

    private void ClearDynamicControls()
    {
        blockToolTip.RemoveAll();
        foreach (Control control in dynamicControls)
        {
            scheduleCanvas.Controls.Remove(control);
            control.Dispose();
        }
        dynamicControls.Clear();
    }

    private static int MinuteToY(int minute, int baseMinute, int scale) =>
        checked(HeaderHeight + (minute - baseMinute) * scale);

    private static string FormatMinute(int minute) => $"{minute / 60:00}:{minute % 60:00}";

    private static string BlockText(WeeklyBlock block) =>
        $"{block.CourseCode}\r\n{block.CourseName}\r\nGrupo {block.GroupNumber}\r\n" +
        $"{FormatMinute(block.StartMinute)}–{FormatMinute(block.EndMinute)}";

    private sealed record Placement(WeeklyBlock Block, int Lane, int InputIndex);
}
