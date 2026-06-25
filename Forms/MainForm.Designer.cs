namespace AuthorsBooksApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem fileExitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem optionsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addAuthorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteAuthorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editAuthorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addBookMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteBookMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editBookMenuItem;

        private System.Windows.Forms.ComboBox cmbAuthors;
        private System.Windows.Forms.ListBox lstBooks;
        private System.Windows.Forms.CheckBox chkFilter;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fileExitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.optionsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addAuthorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteAuthorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editAuthorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addBookMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteBookMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editBookMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmbAuthors = new System.Windows.Forms.ComboBox();
            this.lstBooks = new System.Windows.Forms.ListBox();
            this.chkFilter = new System.Windows.Forms.CheckBox();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();

            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.fileMenuItem,
                this.optionsMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(484, 24);

            this.fileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.fileExitMenuItem});
            this.fileMenuItem.Name = "fileMenuItem";
            this.fileMenuItem.Text = "Файл";

            this.fileExitMenuItem.Name = "fileExitMenuItem";
            this.fileExitMenuItem.Text = "Вихід";
            this.fileExitMenuItem.Click += new System.EventHandler(this.fileExitMenuItem_Click);

            this.optionsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.addAuthorMenuItem,
                this.deleteAuthorMenuItem,
                this.editAuthorMenuItem,
                this.addBookMenuItem,
                this.deleteBookMenuItem,
                this.editBookMenuItem});
            this.optionsMenuItem.Name = "optionsMenuItem";
            this.optionsMenuItem.Text = "Опції";

            this.addAuthorMenuItem.Name = "addAuthorMenuItem";
            this.addAuthorMenuItem.Text = "Додати автора";
            this.addAuthorMenuItem.Click += new System.EventHandler(this.addAuthorMenuItem_Click);

            this.deleteAuthorMenuItem.Name = "deleteAuthorMenuItem";
            this.deleteAuthorMenuItem.Text = "Видалити автора";
            this.deleteAuthorMenuItem.Click += new System.EventHandler(this.deleteAuthorMenuItem_Click);

            this.editAuthorMenuItem.Name = "editAuthorMenuItem";
            this.editAuthorMenuItem.Text = "Редагувати автора";
            this.editAuthorMenuItem.Click += new System.EventHandler(this.editAuthorMenuItem_Click);

            this.addBookMenuItem.Name = "addBookMenuItem";
            this.addBookMenuItem.Text = "Додати книгу";
            this.addBookMenuItem.Click += new System.EventHandler(this.addBookMenuItem_Click);

            this.deleteBookMenuItem.Name = "deleteBookMenuItem";
            this.deleteBookMenuItem.Text = "Видалити книгу";
            this.deleteBookMenuItem.Click += new System.EventHandler(this.deleteBookMenuItem_Click);

            this.editBookMenuItem.Name = "editBookMenuItem";
            this.editBookMenuItem.Text = "Редагувати книгу";
            this.editBookMenuItem.Click += new System.EventHandler(this.editBookMenuItem_Click);

            this.cmbAuthors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuthors.FormattingEnabled = true;
            this.cmbAuthors.Location = new System.Drawing.Point(12, 36);
            this.cmbAuthors.Name = "cmbAuthors";
            this.cmbAuthors.Size = new System.Drawing.Size(460, 23);
            this.cmbAuthors.TabIndex = 0;
            this.cmbAuthors.SelectedIndexChanged += new System.EventHandler(this.cmbAuthors_SelectedIndexChanged);

            this.lstBooks.FormattingEnabled = true;
            this.lstBooks.Location = new System.Drawing.Point(12, 68);
            this.lstBooks.Name = "lstBooks";
            this.lstBooks.Size = new System.Drawing.Size(460, 199);
            this.lstBooks.TabIndex = 1;

            this.chkFilter.AutoSize = true;
            this.chkFilter.Checked = true;
            this.chkFilter.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFilter.Location = new System.Drawing.Point(200, 278);
            this.chkFilter.Name = "chkFilter";
            this.chkFilter.Size = new System.Drawing.Size(86, 19);
            this.chkFilter.TabIndex = 2;
            this.chkFilter.Text = "Фільтрація";
            this.chkFilter.CheckedChanged += new System.EventHandler(this.chkFilter_CheckedChanged);

            this.ClientSize = new System.Drawing.Size(484, 312);
            this.Controls.Add(this.cmbAuthors);
            this.Controls.Add(this.lstBooks);
            this.Controls.Add(this.chkFilter);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(420, 320);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Автори та книги";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
