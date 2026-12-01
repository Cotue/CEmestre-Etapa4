namespace CEmestre.Desktop;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        Text = "CEmestre - Etapa 4";
        Controls.Add(new Label
        {
            Text = $"Core cargado: {CEmestre.Core.CoreInfo.Name}",
            AutoSize = true,
            Location = new Point(20, 20)
        });
    }
}
