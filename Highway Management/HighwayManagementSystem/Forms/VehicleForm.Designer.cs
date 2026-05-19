namespace HighwayManagementSystem;

partial class VehicleForm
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
        lblVehicleNumber = new Label();
        lblDriverName = new Label();
        lblVehicleType = new Label();
        lblTollAmount = new Label();
        lblEntryDate = new Label();
        lblEntryDateValue = new Label();
        lblSearch = new Label();
        txtVehicleNumber = new TextBox();
        txtDriverName = new TextBox();
        cmbVehicleType = new ComboBox();
        txtTollAmount = new TextBox();
        txtSearch = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        btnSearch = new Button();
        dgvRecords = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(25, 18);
        lblTitle.Text = "Vehicle Management";

        lblVehicleNumber.AutoSize = true;
        lblVehicleNumber.Location = new Point(25, 58);
        lblVehicleNumber.Text = "Vehicle Number:";

        lblDriverName.AutoSize = true;
        lblDriverName.Location = new Point(25, 98);
        lblDriverName.Text = "Driver Name:";

        lblVehicleType.AutoSize = true;
        lblVehicleType.Location = new Point(25, 138);
        lblVehicleType.Text = "Vehicle Type:";

        lblTollAmount.AutoSize = true;
        lblTollAmount.Location = new Point(25, 178);
        lblTollAmount.Text = "Toll Amount:";

        lblEntryDate.AutoSize = true;
        lblEntryDate.Location = new Point(25, 218);
        lblEntryDate.Text = "Entry Date:";

        lblEntryDateValue.AutoSize = true;
        lblEntryDateValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblEntryDateValue.Location = new Point(145, 218);
        lblEntryDateValue.Text = "2026-01-01";

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(25, 258);
        lblSearch.Text = "Search:";

        txtVehicleNumber.Location = new Point(145, 55);
        txtVehicleNumber.Size = new Size(185, 24);

        txtDriverName.Location = new Point(145, 95);
        txtDriverName.Size = new Size(185, 24);

        cmbVehicleType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVehicleType.Location = new Point(145, 135);
        cmbVehicleType.Size = new Size(185, 24);
        cmbVehicleType.SelectedIndexChanged += cmbVehicleType_SelectedIndexChanged;

        txtTollAmount.Location = new Point(145, 175);
        txtTollAmount.ReadOnly = true;
        txtTollAmount.Size = new Size(185, 24);
        txtTollAmount.BackColor = Color.White;

        txtSearch.Location = new Point(145, 255);
        txtSearch.Size = new Size(185, 24);

        btnAdd.Location = new Point(360, 52);
        btnAdd.Size = new Size(95, 32);
        btnAdd.Text = "Add";
        btnAdd.Click += btnAdd_Click;

        btnUpdate.Location = new Point(470, 52);
        btnUpdate.Size = new Size(95, 32);
        btnUpdate.Text = "Update";
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Location = new Point(360, 92);
        btnDelete.Size = new Size(95, 32);
        btnDelete.Text = "Delete";
        btnDelete.Click += btnDelete_Click;

        btnClear.Location = new Point(470, 92);
        btnClear.Size = new Size(95, 32);
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;

        btnSearch.Location = new Point(360, 132);
        btnSearch.Size = new Size(95, 32);
        btnSearch.Text = "Search";
        btnSearch.Click += btnSearch_Click;

        dgvRecords.AllowUserToAddRows = false;
        dgvRecords.AllowUserToDeleteRows = false;
        dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRecords.Location = new Point(25, 300);
        dgvRecords.ReadOnly = true;
        dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRecords.Size = new Size(750, 265);
        dgvRecords.CellClick += dgvRecords_CellClick;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 590);
        Controls.Add(dgvRecords);
        Controls.Add(btnSearch);
        Controls.Add(btnClear);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(txtSearch);
        Controls.Add(lblEntryDateValue);
        Controls.Add(lblEntryDate);
        Controls.Add(txtTollAmount);
        Controls.Add(cmbVehicleType);
        Controls.Add(txtDriverName);
        Controls.Add(txtVehicleNumber);
        Controls.Add(lblSearch);
        Controls.Add(lblTollAmount);
        Controls.Add(lblVehicleType);
        Controls.Add(lblDriverName);
        Controls.Add(lblVehicleNumber);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "VehicleForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Vehicle Management";
        ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblVehicleNumber;
    private Label lblDriverName;
    private Label lblVehicleType;
    private Label lblTollAmount;
    private Label lblEntryDate;
    private Label lblEntryDateValue;
    private Label lblSearch;
    private TextBox txtVehicleNumber;
    private TextBox txtDriverName;
    private ComboBox cmbVehicleType;
    private TextBox txtTollAmount;
    private TextBox txtSearch;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private Button btnSearch;
    private DataGridView dgvRecords;
}
