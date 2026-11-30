#nullable disable
namespace Library_Management_System_v0._1.Controls
{
    partial class RoundedTextBox
    {
        private System.ComponentModel.IContainer components = null;
        private PlaceholderTextBox innerTextBox = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            innerTextBox = new PlaceholderTextBox();
            SuspendLayout();
            innerTextBox.BorderStyle = BorderStyle.None;
            innerTextBox.Font = new Font("Segoe UI", 10F);
            innerTextBox.ForeColor = ThemeTokens.Ink;
            innerTextBox.BackColor = Color.White;
            innerTextBox.Name = "innerTextBox";
            innerTextBox.PlaceholderText = string.Empty;
            innerTextBox.Placeholder = string.Empty;
            innerTextBox.HintColor = ThemeTokens.Placeholder;
            innerTextBox.TabIndex = 0;
            innerTextBox.TextChanged += innerTextBox_TextChanged;
            innerTextBox.KeyDown += innerTextBox_KeyDown;
            innerTextBox.Enter += innerTextBox_Enter;
            innerTextBox.Leave += innerTextBox_Leave;
            innerTextBox.MouseEnter += innerTextBox_MouseEnter;
            innerTextBox.MouseLeave += innerTextBox_MouseLeave;
            Controls.Add(innerTextBox);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = ThemeTokens.Cream;
            Name = "RoundedTextBox";
            Size = new Size(370, 44);
            ResumeLayout(false);
        }
    }
}

