using System;
using System.Windows.Forms;

namespace AuthorsBooksApp.Forms
{
    public partial class InputDialogForm : Form
    {
        public string Value => txtValue.Text.Trim();

        public InputDialogForm(string title, string prompt, string initialValue = "")
        {
            InitializeComponent();
            this.Text = title;
            this.lblPrompt.Text = prompt;
            this.txtValue.Text = initialValue;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtValue.Text))
            {
                MessageBox.Show("Поле не може бути порожнім.", "Автори та книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}
