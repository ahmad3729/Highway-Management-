using Microsoft.Data.Sqlite;

namespace HighwayManagementSystem;

// Report form - shows total vehicles and total toll collected
public partial class ReportForm : Form
{
    public ReportForm()
    {
        InitializeComponent();
        FormStyles.ApplyFormStyle(this);
        FormStyles.ApplyTitleLabel(lblTitle);
        FormStyles.ApplyButtonStyle(btnRefresh);
        FormStyles.ApplyButtonStyle(btnClose);
        LoadReport();
    }

    // Load report data from database when form opens
    private void LoadReport()
    {
        using SqliteConnection conn = DatabaseHelper.GetConnection();

        // SQL query - count total vehicles
        string countSql = "SELECT COUNT(*) FROM VehicleRecords";
        using SqliteCommand countCmd = new SqliteCommand(countSql, conn);
        int totalVehicles = Convert.ToInt32(countCmd.ExecuteScalar());

        // Calculate total toll amount from saved toll values
        string sumSql = "SELECT IFNULL(SUM(TollAmount), 0) FROM VehicleRecords";
        using SqliteCommand sumCmd = new SqliteCommand(sumSql, conn);
        double totalToll = Convert.ToDouble(sumCmd.ExecuteScalar());

        lblTotalVehicles.Text = "Total Vehicles: " + totalVehicles;
        lblTotalToll.Text = "Total Toll Collected: " + totalToll;
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        LoadReport();
    }
}
