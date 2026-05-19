namespace HighwayManagementSystem;

partial class VehicleCategoryForm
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
        lblVehicleType = new Label();
        lblTollRate = new Label();
        txtVehicleType = new TextBox();
        txtTollRate = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        dgvCategories = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(25, 18);
        lblTitle.Text = "Vehicle Categories";

        lblVehicleType.AutoSize = true;
        lblVehicleType.Location = new Point(25, 58);
        lblVehicleType.Text = "Vehicle Type:";

        lblTollRate.AutoSize = true;
        lblTollRate.Location = new Point(25, 98);
        lblTollRate.Text = "Toll Rate:";

        txtVehicleType.Location = new Point(140, 55);
        txtVehicleType.Size = new Size(190, 24);

        txtTollRate.Location = new Point(140, 95);
        txtTollRate.Size = new Size(190, 24);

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

        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.Location = new Point(25, 145);
        dgvCategories.ReadOnly = true;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(540, 300);
        dgvCategories.CellClick += dgvCategories_CellClick;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(590, 470);
        Controls.Add(dgvCategories);
        Controls.Add(btnClear);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(txtTollRate);
        Controls.Add(txtVehicleType);
        Controls.Add(lblTollRate);
        Controls.Add(lblVehicleType);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "VehicleCategoryForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Vehicle Categories";
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTitle;
    private Label lblVehicleType;
    private Label lblTollRate;
    private TextBox txtVehicleType;
    private TextBox txtTollRate;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private DataGridView dgvCategories;
}
