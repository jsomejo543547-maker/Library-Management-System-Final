#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class RoundedComboBox
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox innerComboBox = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            innerComboBox = new System.Windows.Forms.ComboBox();
            SuspendLayout();
            innerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            innerComboBox.FlatStyle = FlatStyle.Flat;
            innerComboBox.Font = new Font("Segoe UI", 10F);
            innerComboBox.ForeColor = ThemeTokens.Ink;
            innerComboBox.BackColor = Color.White;
            innerComboBox.FormattingEnabled = true;
            innerComboBox.Name = "innerComboBox";
            innerComboBox.TabIndex = 0;
            innerComboBox.Enter += innerComboBox_Enter;
            innerComboBox.Leave += innerComboBox_Leave;
            Controls.Add(innerComboBox);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = ThemeTokens.Cream;
            Name = "RoundedComboBox";
            Size = new Size(280, 46);
            ResumeLayout(false);
        }
    }
}

