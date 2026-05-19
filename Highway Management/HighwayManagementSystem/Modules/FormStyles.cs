namespace HighwayManagementSystem;

// Simple shared UI colors for all forms (beginner-friendly, no extra libraries)
public static class FormStyles
{
    public static readonly Color FormBackColor = Color.FromArgb(240, 245, 250);
    public static readonly Color HeaderColor = Color.FromArgb(0, 51, 102);
    public static readonly Color ButtonBackColor = Color.FromArgb(0, 70, 130);
    public static readonly Color ButtonForeColor = Color.White;

    // Apply light background to a form
    public static void ApplyFormStyle(Form form)
    {
        form.BackColor = FormBackColor;
    }

    // Apply dark blue style to a button
    public static void ApplyButtonStyle(Button button)
    {
        button.BackColor = ButtonBackColor;
        button.ForeColor = ButtonForeColor;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
    }

    // Apply simple styling to DataGridView
    public static void ApplyGridStyle(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.ColumnHeadersHeight = 32;
        grid.RowTemplate.Height = 28;
        grid.Font = new Font("Segoe UI", 9.5F);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(230, 238, 248);
    }

    // Apply dark blue color to title label
    public static void ApplyTitleLabel(Label label)
    {
        label.ForeColor = HeaderColor;
        label.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
    }
}
