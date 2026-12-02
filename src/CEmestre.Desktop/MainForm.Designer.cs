using CEmestre.Desktop.Controls;

namespace CEmestre.Desktop;

partial class MainForm
{

    private System.ComponentModel.IContainer components = null;

    //Clean up any resources being used
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        rootLayout = new TableLayoutPanel();
        topBarLayout = new TableLayoutPanel();
        lblCatalog = new Label();
        txtCatalogPath = new TextBox();
        btnBrowseCatalog = new Button();
        lblEvaluation = new Label();
        txtEvaluationPath = new TextBox();
        btnBrowseEvaluation = new Button();
        btnLoad = new Button();
        lblCriterion = new Label();
        cmbCriterion = new ComboBox();
        mainSplit = new SplitContainer();
        dgvCombinations = new DataGridView();
        colOrdinal = new DataGridViewTextBoxColumn();
        colCredits = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colReason = new DataGridViewTextBoxColumn();
        rightLayout = new TableLayoutPanel();
        txtDetails = new TextBox();
        weeklyScheduleControl = new WeeklyScheduleControl();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        rootLayout.SuspendLayout();
        topBarLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainSplit).BeginInit();
        mainSplit.Panel1.SuspendLayout();
        mainSplit.Panel2.SuspendLayout();
        mainSplit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCombinations).BeginInit();
        rightLayout.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(topBarLayout, 0, 0);
        rootLayout.Controls.Add(mainSplit, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1240, 740);
        rootLayout.TabIndex = 0;
        // 
        // topBarLayout
        // 
        topBarLayout.AutoSize = true;
        topBarLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        topBarLayout.ColumnCount = 9;
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        topBarLayout.Controls.Add(lblCatalog, 0, 0);
        topBarLayout.Controls.Add(txtCatalogPath, 1, 0);
        topBarLayout.Controls.Add(btnBrowseCatalog, 2, 0);
        topBarLayout.Controls.Add(lblEvaluation, 3, 0);
        topBarLayout.Controls.Add(txtEvaluationPath, 4, 0);
        topBarLayout.Controls.Add(btnBrowseEvaluation, 5, 0);
        topBarLayout.Controls.Add(btnLoad, 6, 0);
        topBarLayout.Controls.Add(lblCriterion, 7, 0);
        topBarLayout.Controls.Add(cmbCriterion, 8, 0);
        topBarLayout.Dock = DockStyle.Top;
        topBarLayout.Location = new Point(0, 0);
        topBarLayout.Margin = new Padding(0);
        topBarLayout.Name = "topBarLayout";
        topBarLayout.Padding = new Padding(8, 8, 8, 6);
        topBarLayout.RowCount = 1;
        topBarLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        topBarLayout.Size = new Size(1240, 46);
        topBarLayout.TabIndex = 0;
        // 
        // lblCatalog
        // 
        lblCatalog.Anchor = AnchorStyles.Left;
        lblCatalog.AutoSize = true;
        lblCatalog.Location = new Point(11, 14);
        lblCatalog.Name = "lblCatalog";
        lblCatalog.Size = new Size(65, 19);
        lblCatalog.TabIndex = 0;
        lblCatalog.Text = "Catálogo:";
        // 
        // txtCatalogPath
        // 
        txtCatalogPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtCatalogPath.Location = new Point(82, 11);
        txtCatalogPath.Name = "txtCatalogPath";
        txtCatalogPath.Size = new Size(216, 27);
        txtCatalogPath.TabIndex = 1;
        // 
        // btnBrowseCatalog
        // 
        btnBrowseCatalog.Anchor = AnchorStyles.Left;
        btnBrowseCatalog.AutoSize = true;
        btnBrowseCatalog.Location = new Point(304, 9);
        btnBrowseCatalog.Name = "btnBrowseCatalog";
        btnBrowseCatalog.Size = new Size(92, 29);
        btnBrowseCatalog.TabIndex = 2;
        btnBrowseCatalog.Text = "Examinar...";
        btnBrowseCatalog.UseVisualStyleBackColor = true;
        // 
        // lblEvaluation
        // 
        lblEvaluation.Anchor = AnchorStyles.Left;
        lblEvaluation.AutoSize = true;
        lblEvaluation.Location = new Point(405, 14);
        lblEvaluation.Margin = new Padding(6, 0, 3, 0);
        lblEvaluation.Name = "lblEvaluation";
        lblEvaluation.Size = new Size(76, 19);
        lblEvaluation.TabIndex = 3;
        lblEvaluation.Text = "Evaluación:";
        // 
        // txtEvaluationPath
        // 
        txtEvaluationPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtEvaluationPath.Location = new Point(487, 11);
        txtEvaluationPath.Name = "txtEvaluationPath";
        txtEvaluationPath.Size = new Size(216, 27);
        txtEvaluationPath.TabIndex = 4;
        // 
        // btnBrowseEvaluation
        // 
        btnBrowseEvaluation.Anchor = AnchorStyles.Left;
        btnBrowseEvaluation.AutoSize = true;
        btnBrowseEvaluation.Location = new Point(709, 9);
        btnBrowseEvaluation.Name = "btnBrowseEvaluation";
        btnBrowseEvaluation.Size = new Size(92, 29);
        btnBrowseEvaluation.TabIndex = 5;
        btnBrowseEvaluation.Text = "Examinar...";
        btnBrowseEvaluation.UseVisualStyleBackColor = true;
        // 
        // btnLoad
        // 
        btnLoad.Anchor = AnchorStyles.Left;
        btnLoad.AutoSize = true;
        btnLoad.Location = new Point(810, 9);
        btnLoad.Margin = new Padding(6, 3, 6, 3);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(85, 29);
        btnLoad.TabIndex = 6;
        btnLoad.Text = "Cargar";
        btnLoad.UseVisualStyleBackColor = true;
        // 
        // lblCriterion
        // 
        lblCriterion.Anchor = AnchorStyles.Left;
        lblCriterion.AutoSize = true;
        lblCriterion.Location = new Point(904, 14);
        lblCriterion.Name = "lblCriterion";
        lblCriterion.Size = new Size(115, 19);
        lblCriterion.TabIndex = 7;
        lblCriterion.Text = "Ordenar por:";
        // 
        // cmbCriterion
        // 
        cmbCriterion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbCriterion.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCriterion.FormattingEnabled = true;
        cmbCriterion.Location = new Point(1025, 10);
        cmbCriterion.Name = "cmbCriterion";
        cmbCriterion.Size = new Size(204, 27);
        cmbCriterion.TabIndex = 8;
        // 
        // mainSplit
        // 
        mainSplit.Dock = DockStyle.Fill;
        mainSplit.FixedPanel = FixedPanel.Panel1;
        mainSplit.Location = new Point(3, 49);
        mainSplit.Name = "mainSplit";
        // 
        // mainSplit.Panel1
        // 
        mainSplit.Panel1.Controls.Add(dgvCombinations);
        mainSplit.Panel1MinSize = 320;
        // 
        // mainSplit.Panel2
        // 
        mainSplit.Panel2.Controls.Add(rightLayout);
        mainSplit.Panel2MinSize = 400;
        mainSplit.Size = new Size(1234, 688);
        mainSplit.SplitterDistance = 440;
        mainSplit.TabIndex = 1;
        // 
        // dgvCombinations
        // 
        dgvCombinations.AllowUserToAddRows = false;
        dgvCombinations.AllowUserToDeleteRows = false;
        dgvCombinations.AllowUserToResizeRows = false;
        dgvCombinations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCombinations.BackgroundColor = SystemColors.Window;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Control;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        dgvCombinations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvCombinations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCombinations.Columns.AddRange(new DataGridViewColumn[] { colOrdinal, colCredits, colStatus, colReason });
        dgvCombinations.Dock = DockStyle.Fill;
        dgvCombinations.Location = new Point(0, 0);
        dgvCombinations.MultiSelect = false;
        dgvCombinations.Name = "dgvCombinations";
        dgvCombinations.ReadOnly = true;
        dgvCombinations.RowHeadersVisible = false;
        dgvCombinations.RowTemplate.Height = 25;
        dgvCombinations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCombinations.Size = new Size(440, 688);
        dgvCombinations.TabIndex = 0;
        // 
        // colOrdinal
        // 
        colOrdinal.FillWeight = 16F;
        colOrdinal.HeaderText = "Ordinal";
        colOrdinal.Name = "colOrdinal";
        colOrdinal.ReadOnly = true;
        colOrdinal.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colCredits
        // 
        colCredits.FillWeight = 18F;
        colCredits.HeaderText = "Créditos";
        colCredits.Name = "colCredits";
        colCredits.ReadOnly = true;
        colCredits.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colStatus
        // 
        colStatus.FillWeight = 22F;
        colStatus.HeaderText = "Estado";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colReason
        // 
        colReason.FillWeight = 44F;
        colReason.HeaderText = "Razón";
        colReason.Name = "colReason";
        colReason.ReadOnly = true;
        colReason.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // rightLayout
        // 
        rightLayout.ColumnCount = 1;
        rightLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rightLayout.Controls.Add(txtDetails, 0, 0);
        rightLayout.Controls.Add(weeklyScheduleControl, 0, 1);
        rightLayout.Dock = DockStyle.Fill;
        rightLayout.Location = new Point(0, 0);
        rightLayout.Name = "rightLayout";
        rightLayout.RowCount = 2;
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145F));
        rightLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rightLayout.Size = new Size(790, 688);
        rightLayout.TabIndex = 0;
        // 
        // txtDetails
        // 
        txtDetails.BackColor = SystemColors.Window;
        txtDetails.Dock = DockStyle.Fill;
        txtDetails.Location = new Point(3, 3);
        txtDetails.Multiline = true;
        txtDetails.Name = "txtDetails";
        txtDetails.ReadOnly = true;
        txtDetails.ScrollBars = ScrollBars.Vertical;
        txtDetails.Size = new Size(784, 139);
        txtDetails.TabIndex = 0;
        // 
        // weeklyScheduleControl
        // 
        weeklyScheduleControl.Dock = DockStyle.Fill;
        weeklyScheduleControl.Location = new Point(3, 148);
        weeklyScheduleControl.Name = "weeklyScheduleControl";
        weeklyScheduleControl.Size = new Size(784, 537);
        weeklyScheduleControl.TabIndex = 1;
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStrip.Location = new Point(0, 740);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1240, 26);
        statusStrip.TabIndex = 1;
        statusStrip.Text = "statusStrip";
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(165, 20);
        lblStatus.Spring = true;
        lblStatus.Text = "Sin datos cargados.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1240, 766);
        Controls.Add(rootLayout);
        Controls.Add(statusStrip);
        MinimumSize = new Size(920, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "CEmestre - Explorador de Combinaciones";
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        topBarLayout.ResumeLayout(false);
        topBarLayout.PerformLayout();
        mainSplit.Panel1.ResumeLayout(false);
        mainSplit.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)mainSplit).EndInit();
        mainSplit.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvCombinations).EndInit();
        rightLayout.ResumeLayout(false);
        rightLayout.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel rootLayout;
    private TableLayoutPanel topBarLayout;
    private Label lblCatalog;
    private TextBox txtCatalogPath;
    private Button btnBrowseCatalog;
    private Label lblEvaluation;
    private TextBox txtEvaluationPath;
    private Button btnBrowseEvaluation;
    private Button btnLoad;
    private Label lblCriterion;
    private ComboBox cmbCriterion;
    private SplitContainer mainSplit;
    private DataGridView dgvCombinations;
    private DataGridViewTextBoxColumn colOrdinal;
    private DataGridViewTextBoxColumn colCredits;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colReason;
    private TableLayoutPanel rightLayout;
    private TextBox txtDetails;
    private WeeklyScheduleControl weeklyScheduleControl;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;
}