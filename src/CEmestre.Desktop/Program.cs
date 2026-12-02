using CEmestre.Core.Domain;
using CEmestre.Core.IO;
using CEmestre.Core.Presentation;
using CEmestre.Desktop.Controls;

namespace CEmestre.Desktop;

// Temporal: no versionar este archivo como Program.cs de producción.
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var form = new Form
        {
            Text = "KANE3-52 - Pruebas 07B",
            ClientSize = new Size(1100, 700),
            MinimumSize = new Size(480, 350),
            StartPosition = FormStartPosition.CenterScreen
        };
        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Padding = new Padding(5)
        };
        var status = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            Padding = new Padding(6),
            BackColor = Color.WhiteSmoke,
            Text = "Pendiente de ejecutar."
        };
        var schedule = new WeeklyScheduleControl { Dock = DockStyle.Fill };
        form.Controls.Add(schedule);
        form.Controls.Add(status);
        form.Controls.Add(buttons);

        // Datos copiados exactamente del catálogo IC (salida.json), grupos 1.
        // Este conjunto de tres sesiones es una selección de prueba, no una combinación de Prolog.
        WeeklyBlock[] catalogSample =
        [
            new(WeekDay.Tuesday, 450, 560, "CE1101", "introducción a la programación", 1),
            new(WeekDay.Thursday, 450, 560, "CE1101", "introducción a la programación", 1),
            new(WeekDay.Monday, 570, 680, "CS1502", "introducción a la técnica ciencia y tecnología", 1)
        ];
        WeeklyBlock[] extremes =
        [
            .. catalogSample,
            new(WeekDay.Monday, 0, 30, "TEST01", "Madrugada", 1),
            new(WeekDay.Monday, 600, 645, "TEST02", "Superposición sintética", 2),
            new(WeekDay.Monday, 600, 645, "TEST02", "Superposición sintética", 2),
            new(WeekDay.Monday, 680, 695, "TEST03", "Sesión corta adyacente", 3),
            new(WeekDay.Saturday, 1380, 1439, "TEST04", "Sábado nocturno", 4)
        ];
        IReadOnlyList<WeeklyBlock> current = Array.Empty<WeeklyBlock>();
        string currentName = "Vacío";
        CombinationDataset? dataset = null;

        void ShowCase(string name, Func<IReadOnlyList<WeeklyBlock>> getBlocks, bool repeat = false)
        {
            try
            {
                IReadOnlyList<WeeklyBlock> blocks = getBlocks();
                Control canvas = schedule.Controls.Find("scheduleCanvas", true).Single();
                Control[] previous = canvas.Controls.Cast<Control>().ToArray();
                schedule.ShowSchedule(blocks);
                Require(previous.All(control => control.IsDisposed), "Quedaron controles anteriores sin disponer.");
                Label[] labels = canvas.Controls.OfType<Label>().Where(label => label.Tag is WeeklyBlock).ToArray();
                Require(labels.Length == blocks.Count, "Cantidad de sesiones incorrecta.");
                Require(canvas.Controls.OfType<Label>().Count(label => label.Name.StartsWith("dayHeader", StringComparison.Ordinal)) == 6,
                    "No hay exactamente seis encabezados.");
                if (repeat)
                    Require(canvas.Controls.Count == previous.Length, "Cambió la cantidad de controles al repetir la misma entrada.");

                int scale = 1;
                int baseMinute = blocks.Count == 0 ? 420 : blocks.Min(block => block.StartMinute) / 60 * 60;
                if (labels.Length != 0)
                {
                    var first = (WeeklyBlock)labels[0].Tag!;
                    scale = labels[0].Height / (first.EndMinute - first.StartMinute);
                    Require(scale >= 1, "Escala inválida.");
                }
                for (int i = 0; i < blocks.Count; i++)
                {
                    WeeklyBlock block = blocks[i];
                    Label label = labels.Single(item => item.Name == $"sessionBlock{i + 1}");
                    Require(ReferenceEquals(label.Tag, block), "Se perdió la identidad de una sesión.");
                    Require(label.Top == 48 + (block.StartMinute - baseMinute) * scale, "Posición vertical incorrecta.");
                    Require(label.Height == (block.EndMinute - block.StartMinute) * scale, "Duración visual incorrecta.");
                    Control header = canvas.Controls.Find($"dayHeader{(int)block.Day}", false).Single();
                    Require(label.Left >= header.Left && label.Right <= header.Right, "Sesión fuera de su día.");
                    Require(label.Text.Contains(block.CourseCode, StringComparison.Ordinal) &&
                        label.Text.Contains(block.CourseName, StringComparison.Ordinal) &&
                        label.Text.Contains($"Grupo {block.GroupNumber}", StringComparison.Ordinal), "Texto incompleto.");
                    Require(canvas.ClientRectangle.Contains(label.Bounds), "Sesión fuera del lienzo.");
                }
                for (int i = 0; i < labels.Length; i++)
                    for (int j = i + 1; j < labels.Length; j++)
                        Require(!labels[i].Bounds.IntersectsWith(labels[j].Bounds), "Dos bloques se ocultan entre sí.");
                if (blocks.Count == 0)
                {
                    Require(canvas.Controls.Find("emptyScheduleLabel", false).Length == 1, "Falta estado vacío.");
                    Require(canvas.Controls.Find("timeLabel420", false).Length == 1 &&
                        canvas.Controls.Find("timeLabel1080", false).Length == 1, "Eje vacío incorrecto.");
                }

                current = blocks;
                currentName = name;
                status.ForeColor = Color.DarkGreen;
                status.Text = $"OK | {name} | Sesiones: {labels.Length}/{blocks.Count} | Escala: {scale} px/min | " +
                    $"Controles actuales: {canvas.Controls.Count} | Anteriores dispuestos: {previous.Length}.\r\n" +
                    "Geometría, columnas, contenido y limpieza comprobados. Revisar lectura y scroll visualmente.";
            }
            catch (Exception ex)
            {
                status.ForeColor = Color.DarkRed;
                status.Text = $"FALLO | {name} | {ex.Message}";
                MessageBox.Show(form, ex.ToString(), "Prueba fallida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        IReadOnlyList<WeeklyBlock> LoadReal(bool accepted)
        {
            if (dataset is null)
            {
                string fixtures = FindRealFixtures();
                ICombinationSource source = new JsonFilesCombinationAdapter();
                dataset = source.Load(Path.Combine(fixtures, "salida.json"), Path.Combine(fixtures, "evaluacion_ic.json"));
            }
            Combination combination = dataset.Combinations.First(item => item.IsAccepted == accepted && item.Selections.Count > 0);
            return WeeklyScheduleProjector.Project(combination);
        }

        void AddButton(string text, Action action)
        {
            var button = new Button { Text = text, AutoSize = true };
            button.Click += (_, _) => action();
            buttons.Controls.Add(button);
        }
        AddButton("Catálogo CE/CS", () => ShowCase("Catálogo CE/CS", () => catalogSample));
        AddButton("Extremos y solapamiento", () => ShowCase("Extremos", () => extremes));
        AddButton("Vacío", () => ShowCase("Vacío", () => Array.Empty<WeeklyBlock>()));
        AddButton("Real aceptada", () => ShowCase("Real aceptada", () => LoadReal(true)));
        AddButton("Real rechazada", () => ShowCase("Real rechazada", () => LoadReal(false)));
        AddButton("Repetir", () => ShowCase(currentName, () => current, true));
        form.Shown += (_, _) => ShowCase("Catálogo CE/CS", () => catalogSample);
        Application.Run(form);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static string FindRealFixtures()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            string path = Path.Combine(dir.FullName, "tests", "fixtures", "real");
            if (File.Exists(Path.Combine(path, "salida.json")) && File.Exists(Path.Combine(path, "evaluacion_ic.json")))
                return path;
        }
        throw new DirectoryNotFoundException("No se encontraron tests/fixtures/real/salida.json y evaluacion_ic.json.");
    }
}
