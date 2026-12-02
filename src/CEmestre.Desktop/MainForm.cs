using System.Text;
using CEmestre.Core.Application;
using CEmestre.Core.Domain;
using CEmestre.Core.IO;
using CEmestre.Core.Ordering;
using CEmestre.Core.Presentation;

namespace CEmestre.Desktop;

public partial class MainForm : Form
{
    private readonly ICombinationSource? _source;
    private readonly ExplorerSession? _session;
    private readonly List<IOrderingCriterion> _criteria = [];
    private bool _suppressUiEvents;
    private bool _hasPendingInputs;
    private string? _lastLoadError;

    public MainForm()
    {
        InitializeComponent();
        Text = "CEmestre - Explorador de Combinaciones";
        lblStatus.Text = "Sin datos cargados.";
    }

    public MainForm(
        ICombinationSource source,
        ExplorerSession session,
        IReadOnlyList<IOrderingCriterion> criteria)
        : this()
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(criteria);

        if (criteria.Count == 0)
            throw new ArgumentException("La lista de criterios de ordenamiento no puede estar vacía.", nameof(criteria));

        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        bool currentFound = false;

        foreach (IOrderingCriterion criterion in criteria)
        {
            if (criterion is null)
                throw new ArgumentException("La lista de criterios contiene un elemento nulo.", nameof(criteria));
            if (!seenIds.Add(criterion.Id))
                throw new ArgumentException($"El identificador de criterio '{criterion.Id}' está duplicado.", nameof(criteria));
            if (ReferenceEquals(criterion, session.CurrentCriterion) ||
                string.Equals(criterion.Id, session.CurrentCriterion.Id, StringComparison.Ordinal))
            {
                currentFound = true;
            }
            _criteria.Add(criterion);
        }

        if (!currentFound)
            throw new ArgumentException("El criterio activo de la sesión debe pertenecer a la lista de criterios.", nameof(session));

        _source = source;
        _session = session;

        RegisterEvents();
        BindCriteria();
        RefreshView();
    }

    private void RegisterEvents()
    {
        btnBrowseCatalog.Click += (_, _) => BrowseJsonFile(txtCatalogPath, "Seleccionar catálogo JSON");
        btnBrowseEvaluation.Click += (_, _) => BrowseJsonFile(txtEvaluationPath, "Seleccionar evaluación JSON");
        txtCatalogPath.TextChanged += OnInputPathChanged;
        txtEvaluationPath.TextChanged += OnInputPathChanged;
        btnLoad.Click += (_, _) => LoadCombinations();
        cmbCriterion.SelectedIndexChanged += OnCriterionChanged;
        dgvCombinations.SelectionChanged += OnCombinationSelectionChanged;
    }

    private void BindCriteria()
    {
        _suppressUiEvents = true;
        try
        {
            cmbCriterion.DisplayMember = nameof(IOrderingCriterion.Label);
            cmbCriterion.DataSource = _criteria;
            int activeIndex = _criteria.FindIndex(c =>
                ReferenceEquals(c, _session!.CurrentCriterion) ||
                string.Equals(c.Id, _session.CurrentCriterion.Id, StringComparison.Ordinal));
            cmbCriterion.SelectedIndex = activeIndex >= 0 ? activeIndex : 0;
        }
        finally
        {
            _suppressUiEvents = false;
        }
    }

    private void BrowseJsonFile(TextBox target, string title)
    {
        using var dialog = new OpenFileDialog
        {
            Title = title,
            Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (!string.IsNullOrWhiteSpace(target.Text))
        {
            string? directory = Path.GetDirectoryName(target.Text);
            if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
                dialog.InitialDirectory = directory;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        if (!string.Equals(target.Text, dialog.FileName, StringComparison.Ordinal))
            target.Text = dialog.FileName;
    }

    private void OnInputPathChanged(object? sender, EventArgs e)
    {
        if (_suppressUiEvents)
            return;

        _hasPendingInputs = true;
        _lastLoadError = null;
        UpdateStatusBar();
    }

    private void LoadCombinations()
    {
        if (_source is null || _session is null)
            return;

        string catalogPath = txtCatalogPath.Text.Trim();
        string evaluationPath = txtEvaluationPath.Text.Trim();

        if (string.IsNullOrWhiteSpace(catalogPath) || string.IsNullOrWhiteSpace(evaluationPath))
        {
            _lastLoadError = "Debe indicar ambas rutas (catálogo y evaluación) antes de cargar.";
            UpdateStatusBar();
            MessageBox.Show(this, _lastLoadError, "Rutas incompletas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetControlsEnabled(false);
        try
        {
            CombinationDataset dataset = _source.Load(catalogPath, evaluationPath);
            _session.Replace(dataset);
            _hasPendingInputs = false;
            _lastLoadError = null;
            RefreshView();
        }
        catch (DataLoadException ex)
        {
            _session.Clear();
            _hasPendingInputs = false;
            _lastLoadError = $"Error [{ex.Code}]: {ex.Message}";
            RefreshView();
            MessageBox.Show(this, $"{ex.Code}: {ex.Message}", "Error al cargar datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetControlsEnabled(true);
        }
    }

    private void OnCriterionChanged(object? sender, EventArgs e)
    {
        if (_suppressUiEvents || _session is null)
            return;

        if (cmbCriterion.SelectedItem is IOrderingCriterion selectedCriterion)
        {
            _session.ChangeCriterion(selectedCriterion);
            RefreshView();
        }
    }

    private void OnCombinationSelectionChanged(object? sender, EventArgs e)
    {
        if (_suppressUiEvents || _session is null)
            return;

        if (dgvCombinations.SelectedRows.Count == 0)
            return;

        if (dgvCombinations.SelectedRows[0].Tag is int ordinal)
        {
            _session.Select(ordinal);
            RefreshSelectionDetails();
        }
    }

    private void RefreshView()
    {
        if (_session is null)
            return;

        _suppressUiEvents = true;
        try
        {
            dgvCombinations.Rows.Clear();

            foreach (Combination combination in _session.OrderedCombinations)
            {
                string statusText = combination.IsAccepted ? "Válida" : "Rechazada";
                string reasonText = combination.Reason is null ? string.Empty : ReasonFormatter.Format(combination.Reason);

                int rowIndex = dgvCombinations.Rows.Add(
                    combination.Ordinal,
                    combination.TotalCredits,
                    statusText,
                    reasonText);

                dgvCombinations.Rows[rowIndex].Tag = combination.Ordinal;
            }

            dgvCombinations.ClearSelection();

            if (_session.SelectedCombination is not null)
            {
                int selectedOrdinal = _session.SelectedCombination.Ordinal;
                foreach (DataGridViewRow row in dgvCombinations.Rows)
                {
                    if (row.Tag is int rowOrdinal && rowOrdinal == selectedOrdinal)
                    {
                        row.Selected = true;
                        if (row.Cells.Count > 0)
                            dgvCombinations.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }
        }
        finally
        {
            _suppressUiEvents = false;
        }

        RefreshSelectionDetails();
        UpdateStatusBar();
    }

    private void RefreshSelectionDetails()
    {
        Combination? selected = _session?.SelectedCombination;
        if (selected is null)
        {
            txtDetails.Text = string.Empty;
            weeklyScheduleControl.ShowSchedule(Array.Empty<WeeklyBlock>());
            return;
        }

        txtDetails.Text = FormatDetails(selected);
        weeklyScheduleControl.ShowSchedule(WeeklyScheduleProjector.Project(selected));
    }

    private static string FormatDetails(Combination combination)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Combinación #{combination.Ordinal} | Estado: {(combination.IsAccepted ? "Válida" : "Rechazada")} | Créditos totales: {combination.TotalCredits}");

        if (combination.Reason is not null)
            sb.AppendLine($"Razón: {ReasonFormatter.Format(combination.Reason)}");

        if (combination.Selections.Count == 0)
        {
            sb.Append("Combinación sin cursos");
            return sb.ToString();
        }

        sb.AppendLine("Cursos:");
        foreach (CourseSelection selection in combination.Selections)
            sb.AppendLine($"  - {selection.Course.Code}: {selection.Course.Name} (Grupo {selection.Group.Number})");

        return sb.ToString().TrimEnd();
    }

    private void UpdateStatusBar()
    {
        if (_lastLoadError is not null)
        {
            lblStatus.Text = _lastLoadError;
            return;
        }

        if (_hasPendingInputs)
        {
            lblStatus.Text = "Entradas pendientes de cargar.";
            return;
        }

        if (_session?.Dataset is null)
        {
            lblStatus.Text = "Sin datos cargados.";
            return;
        }

        int total = _session.Dataset.Combinations.Count;
        if (total == 0)
        {
            lblStatus.Text = "Dataset vacío (0 combinaciones).";
            return;
        }

        int validCount = _session.Dataset.Combinations.Count(c => c.IsAccepted);
        lblStatus.Text = $"Cargado: {total} combinaciones, {validCount} válidas.";
    }

    private void SetControlsEnabled(bool enabled)
    {
        txtCatalogPath.Enabled = enabled;
        btnBrowseCatalog.Enabled = enabled;
        txtEvaluationPath.Enabled = enabled;
        btnBrowseEvaluation.Enabled = enabled;
        btnLoad.Enabled = enabled;
        cmbCriterion.Enabled = enabled;
        dgvCombinations.Enabled = enabled;
    }
}