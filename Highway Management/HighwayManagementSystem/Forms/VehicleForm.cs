using Microsoft.Data.Sqlite;
using System.Data;

namespace HighwayManagementSystem;

// Vehicle management form - CRUD with auto toll from VehicleCategories
public partial class VehicleForm : Form
{
    private int selectedId = 0;

    public VehicleForm()
    {
        InitializeComponent();
        FormStyles.ApplyFormStyle(this);
        FormStyles.ApplyTitleLabel(lblTitle);
        FormStyles.ApplyButtonStyle(btnAdd);
        FormStyles.ApplyButtonStyle(btnUpdate);
        FormStyles.ApplyButtonStyle(btnDelete);
        FormStyles.ApplyButtonStyle(btnClear);
        FormStyles.ApplyButtonStyle(btnSearch);
        FormStyles.ApplyGridStyle(dgvRecords);

        // Show current date automatically (user does not type date)
        lblEntryDateValue.Text = DateTime.Now.ToString("yyyy-MM-dd");

        LoadVehicleTypes();
        LoadRecords();
    }

    // Load vehicle categories into ComboBox from database
    private void LoadVehicleTypes()
    {
        cmbVehicleType.Items.Clear();

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = "SELECT VehicleType FROM VehicleCategories ORDER BY VehicleType";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        using SqliteDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            string? typeName = reader["VehicleType"].ToString();
            if (!string.IsNullOrEmpty(typeName))
                cmbVehicleType.Items.Add(typeName);
        }

        if (cmbVehicleType.Items.Count > 0)
            cmbVehicleType.SelectedIndex = 0;
    }

    // Automatically set toll amount from selected vehicle category
    private void SetTollFromCategory()
    {
        if (cmbVehicleType.SelectedItem == null)
        {
            txtTollAmount.Text = "0";
            return;
        }

        string vehicleType = cmbVehicleType.SelectedItem.ToString() ?? "";

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = "SELECT TollRate FROM VehicleCategories WHERE VehicleType = @vtype";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vtype", vehicleType);
        object? result = cmd.ExecuteScalar();

        if (result != null)
            txtTollAmount.Text = result.ToString();
        else
            txtTollAmount.Text = "0";
    }

    // Load records into DataGridView using SELECT query
    private void LoadRecords()
    {
        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = @"SELECT Id, VehicleNumber, DriverName, VehicleType, TollAmount, EntryDate
                       FROM VehicleRecords";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        using SqliteDataReader reader = cmd.ExecuteReader();

        DataTable table = new DataTable();
        table.Load(reader);
        dgvRecords.DataSource = table;

        if (dgvRecords.Columns.Count > 0)
            dgvRecords.Columns["Id"].Visible = false;
    }

    private bool ValidateFields()
    {
        if (txtVehicleNumber.Text.Trim() == "" ||
            txtDriverName.Text.Trim() == "" ||
            cmbVehicleType.SelectedItem == null ||
            txtTollAmount.Text.Trim() == "")
        {
            MessageBox.Show("Please fill all fields and select a vehicle type!", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!double.TryParse(txtTollAmount.Text.Trim(), out _))
        {
            MessageBox.Show("Toll amount is invalid. Please select a valid vehicle type.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void ClearFields()
    {
        selectedId = 0;
        txtVehicleNumber.Clear();
        txtDriverName.Clear();
        txtSearch.Clear();
        lblEntryDateValue.Text = DateTime.Now.ToString("yyyy-MM-dd");

        if (cmbVehicleType.Items.Count > 0)
            cmbVehicleType.SelectedIndex = 0;

        SetTollFromCategory();
    }

    // Button click - INSERT vehicle record into database
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateFields()) return;

        SetTollFromCategory();

        // Save current date automatically
        string entryDate = DateTime.Now.ToString("yyyy-MM-dd");
        lblEntryDateValue.Text = entryDate;

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = @"INSERT INTO VehicleRecords (VehicleNumber, DriverName, VehicleType, TollAmount, EntryDate)
                       VALUES (@vnum, @dname, @vtype, @toll, @edate)";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vnum", txtVehicleNumber.Text.Trim());
        cmd.Parameters.AddWithValue("@dname", txtDriverName.Text.Trim());
        cmd.Parameters.AddWithValue("@vtype", cmbVehicleType.SelectedItem!.ToString());
        cmd.Parameters.AddWithValue("@toll", double.Parse(txtTollAmount.Text.Trim()));
        cmd.Parameters.AddWithValue("@edate", entryDate);
        cmd.ExecuteNonQuery();

        MessageBox.Show("Record added successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearFields();
        LoadRecords();
    }

    // Button click - UPDATE selected record
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Select a record from the table first!", "Update",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidateFields()) return;

        SetTollFromCategory();

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = @"UPDATE VehicleRecords SET VehicleNumber=@vnum, DriverName=@dname,
                       VehicleType=@vtype, TollAmount=@toll WHERE Id=@id";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vnum", txtVehicleNumber.Text.Trim());
        cmd.Parameters.AddWithValue("@dname", txtDriverName.Text.Trim());
        cmd.Parameters.AddWithValue("@vtype", cmbVehicleType.SelectedItem!.ToString());
        cmd.Parameters.AddWithValue("@toll", double.Parse(txtTollAmount.Text.Trim()));
        cmd.Parameters.AddWithValue("@id", selectedId);
        cmd.ExecuteNonQuery();

        MessageBox.Show("Record updated successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearFields();
        LoadRecords();
    }

    // Button click - DELETE selected record
    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Select a record from the table first!", "Delete",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show("Are you sure you want to delete this record?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            using SqliteConnection conn = DatabaseHelper.GetConnection();

            string sql = "DELETE FROM VehicleRecords WHERE Id=@id";
            using SqliteCommand cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", selectedId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Record deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadRecords();
        }
    }

    // Button click - SEARCH records
    private void btnSearch_Click(object sender, EventArgs e)
    {
        string searchText = txtSearch.Text.Trim();
        if (searchText == "")
        {
            LoadRecords();
            return;
        }

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = @"SELECT Id, VehicleNumber, DriverName, VehicleType, TollAmount, EntryDate
                       FROM VehicleRecords
                       WHERE VehicleNumber LIKE @s OR DriverName LIKE @s OR VehicleType LIKE @s";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@s", "%" + searchText + "%");
        using SqliteDataReader reader = cmd.ExecuteReader();

        DataTable table = new DataTable();
        table.Load(reader);
        dgvRecords.DataSource = table;

        if (dgvRecords.Columns.Count > 0)
            dgvRecords.Columns["Id"].Visible = false;
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        LoadRecords();
    }

    // When vehicle type changes, automatically fill toll amount
    private void cmbVehicleType_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetTollFromCategory();
    }

    // Row click - load selected record into form fields
    private void dgvRecords_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvRecords.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtVehicleNumber.Text = row.Cells["VehicleNumber"].Value?.ToString();
            txtDriverName.Text = row.Cells["DriverName"].Value?.ToString();

            string vehicleType = row.Cells["VehicleType"].Value?.ToString() ?? "";
            int index = cmbVehicleType.Items.IndexOf(vehicleType);
            if (index >= 0)
                cmbVehicleType.SelectedIndex = index;

            txtTollAmount.Text = row.Cells["TollAmount"].Value?.ToString();
            lblEntryDateValue.Text = row.Cells["EntryDate"].Value?.ToString();
        }
    }
}
