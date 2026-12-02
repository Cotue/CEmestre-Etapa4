#nullable enable

namespace CEmestre.Desktop.Controls
{
    partial class WeeklyScheduleControl
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel scrollPanel = null!;
        private Panel scheduleCanvas = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            scrollPanel = new Panel();
            scheduleCanvas = new Panel();
            scrollPanel.SuspendLayout();
            SuspendLayout();
            // scrollPanel
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.WhiteSmoke;
            scrollPanel.Controls.Add(scheduleCanvas);
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.Location = new Point(0, 0);
            scrollPanel.Name = "scrollPanel";
            scrollPanel.Size = new Size(1000, 600);
            scrollPanel.TabIndex = 0;
            // scheduleCanvas
            scheduleCanvas.BackColor = Color.White;
            scheduleCanvas.Location = new Point(0, 0);
            scheduleCanvas.Name = "scheduleCanvas";
            scheduleCanvas.Size = new Size(1400, 1000);
            scheduleCanvas.TabIndex = 0;
            // WeeklyScheduleControl
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(scrollPanel);
            Name = "WeeklyScheduleControl";
            Size = new Size(1000, 600);
            scrollPanel.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
