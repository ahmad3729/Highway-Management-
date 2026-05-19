using Microsoft.Data.Sqlite;
using System.Data;

namespace HighwayManagementSystem;

// Vehicle category form - CRUD for VehicleCategories table (second entity)
public partial class VehicleCategoryForm : Form
{
    private int selectedCategoryId = 0;

    public VehicleCategoryForm()
    {
        InitializeComponent();
        FormStyles.ApplyFormStyle(this);
        FormStyles.ApplyTitleLabel(lblTitle);
        FormStyles.ApplyButtonStyle(btnAdd);
        FormStyles.ApplyButtonStyle(btnUpdate);
        FormStyles.ApplyButtonStyle(btnDelete);
        FormStyles.ApplyButtonStyle(btnClear);
        FormStyles.ApplyGridStyle(dgvCategories);
        LoadCategories();
    }

    // Load records into DataGridView using SELECT query
    private void LoadCategories()
    {
        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = "SELECT CategoryId, VehicleType, TollRate FROM VehicleCategories";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        using SqliteDataReader reader = cmd.ExecuteReader();

        DataTable table = new DataTable();
        table.Load(reader);
        dgvCategories.DataSource = table;

        if (dgvCategories.Columns.Count > 0)
            dgvCategories.Columns["CategoryId"].Visible = false;
    }

    private bool ValidateFields()
    {
        if (txtVehicleType.Text.Trim() == "" || txtTollRate.Text.Trim() == "")
        {
            MessageBox.Show("Please fill all fields!", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!double.TryParse(txtTollRate.Text.Trim(), out _))
        {
            MessageBox.Show("Toll Rate must be a number!", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void ClearFields()
    {
        selectedCategoryId = 0;
        txtVehicleType.Clear();
        txtTollRate.Clear();
    }

    // Button click - INSERT new category
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateFields()) return;

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = "INSERT INTO VehicleCategories (VehicleType, TollRate) VALUES (@vtype, @rate)";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vtype", txtVehicleType.Text.Trim());
        cmd.Parameters.AddWithValue("@rate", double.Parse(txtTollRate.Text.Trim()));
        cmd.ExecuteNonQuery();

        MessageBox.Show("Category added successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearFields();
        LoadCategories();
    }

    // Button click - UPDATE selected category
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedCategoryId == 0)
        {
            MessageBox.Show("Select a category from the table first!", "Update",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!ValidateFields()) return;

        using SqliteConnection conn = DatabaseHelper.GetConnection();

        string sql = "UPDATE VehicleCategories SET VehicleType=@vtype, TollRate=@rate WHERE CategoryId=@id";
        using SqliteCommand cmd = new SqliteCommand(sql, conn);
        cmd.Parameters.AddWithValue("@vtype", txtVehicleType.Text.Trim());
        cmd.Parameters.AddWithValue("@rate", double.Parse(txtTollRate.Text.Trim()));
        cmd.Parameters.AddWithValue("@id", selectedCategoryId);
        cmd.ExecuteNonQuery();

        MessageBox.Show("Category updated successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        ClearFields();
        LoadCategories();
    }

    // Button click - DELETE selected category
    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedCategoryId == 0)
        {
            MessageBox.Show("Select a category from the table first!", "Delete",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult result = MessageBox.Show("Are you sure you want to delete this category?",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            using SqliteConnection conn = DatabaseHelper.GetConnection();

            string sql = "DELETE FROM VehicleCategories WHERE CategoryId=@id";
            using SqliteCommand cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", selectedCategoryId);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Category deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
            LoadCategories();
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        LoadCategories();
    }

    // Row click - load selected category into text boxes
    private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
            selectedCategoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);
            txtVehicleType.Text = row.Cells["VehicleType"].Value?.ToString();
            txtTollRate.Text = row.Cells["TollRate"].Value?.ToString();
        }
    }
}
