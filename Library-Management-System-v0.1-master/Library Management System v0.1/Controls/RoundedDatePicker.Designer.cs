#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class RoundedDatePicker
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DateTimePicker innerPicker = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            innerPicker = new System.Windows.Forms.DateTimePicker();
            SuspendLayout();
            innerPicker.Format = DateTimePickerFormat.Short;
            innerPicker.Font = new Font("Segoe UI", 10F);
            innerPicker.CalendarForeColor = ThemeTokens.Ink;
            innerPicker.CalendarMonthBackground = Color.White;
            innerPicker.Name = "innerPicker";
            innerPicker.TabIndex = 0;
            innerPicker.Enter += innerPicker_Enter;
            innerPicker.Leave += innerPicker_Leave;
            Controls.Add(innerPicker);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = ThemeTokens.Cream;
            Name = "RoundedDatePicker";
            Size = new Size(260, 46);
            ResumeLayout(false);
        }
    }
}

