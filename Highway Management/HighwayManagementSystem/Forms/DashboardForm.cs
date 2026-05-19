namespace HighwayManagementSystem;

// Dashboard - main menu with navigation buttons
public partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();
        FormStyles.ApplyFormStyle(this);
        FormStyles.ApplyTitleLabel(lblTitle);
        FormStyles.ApplyButtonStyle(btnVehicleRecords);
        FormStyles.ApplyButtonStyle(btnVehicleCategories);
        FormStyles.ApplyButtonStyle(btnReport);

        // Create SQLite database and tables on first load
        DatabaseHelper.CreateDatabase();
    }

    // Button click - open vehicle management form
    private void btnVehicleRecords_Click(object sender, EventArgs e)
    {
        VehicleForm vehicleForm = new VehicleForm();
        vehicleForm.ShowDialog();
    }

    // Button click - open vehicle categories form (second entity)
    private void btnVehicleCategories_Click(object sender, EventArgs e)
    {
        VehicleCategoryForm categoryForm = new VehicleCategoryForm();
        categoryForm.ShowDialog();
    }

    // Button click - open report form
    private void btnReport_Click(object sender, EventArgs e)
    {
        ReportForm reportForm = new ReportForm();
        reportForm.ShowDialog();
    }

    private void DashboardForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        Application.Exit();
    }
}
