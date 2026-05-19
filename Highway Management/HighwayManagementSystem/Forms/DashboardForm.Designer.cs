namespace HighwayManagementSystem;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        btnVehicleRecords = new Button();
        btnVehicleCategories = new Button();
        btnReport = new Button();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(55, 28);
        lblTitle.Text = "HIGHWAY MANAGEMENT";

        btnVehicleRecords.Location = new Point(60, 85);
        btnVehicleRecords.Size = new Size(280, 42);
        btnVehicleRecords.Text = "Vehicle Management";
        btnVehicleRecords.Click += btnVehicleRecords_Click;

        btnVehicleCategories.Location = new Point(60, 140);
        btnVehicleCategories.Size = new Size(280, 42);
        btnVehicleCategories.Text = "Vehicle Categories";
        btnVehicleCategories.Click += btnVehicleCategories_Click;

        btnReport.Location = new Point(60, 195);
        btnReport.Size = new Size(280, 42);
        btnReport.Text = "View Report";
        btnReport.Click += btnReport_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(400, 280);
        Controls.Add(btnReport);
        Controls.Add(btnVehicleCategories);
        Controls.Add(btnVehicleRecords);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "DashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "HIGHWAY MANAGEMENT";
        FormClosed += DashboardForm_FormClosed;
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Button btnVehicleRecords;
    private Button btnVehicleCategories;
    private Button btnReport;
}
