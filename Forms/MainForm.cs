using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using AuthorsBooksApp.Models;

namespace AuthorsBooksApp.Forms
{
    public partial class MainForm : Form
    {
        private readonly LibraryContext _context;

        public MainForm()
        {
            InitializeComponent();
            _context = new LibraryContext();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            var selectedId = (cmbAuthors.SelectedItem as Author)?.Id;

            var authors = _context.Authors
                .AsNoTracking()
                .OrderBy(a => a.Name)
                .ToList();

            cmbAuthors.DisplayMember = nameof(Author.Name);
            cmbAuthors.DataSource = authors;

            if (selectedId.HasValue)
            {
                var match = authors.FirstOrDefault(a => a.Id == selectedId.Value);
                if (match != null)
                {
                    cmbAuthors.SelectedItem = match;
                }
            }

            LoadBooks();
        }

        private void LoadBooks()
        {
            lstBooks.DataSource = null;
            lstBooks.DisplayMember = nameof(Book.Title);

            if (chkFilter.Checked)
            {
                var selectedAuthor = cmbAuthors.SelectedItem as Author;
                if (selectedAuthor == null)
                {
                    lstBooks.DataSource = Array.Empty<Book>();
                    return;
                }

                var books = _context.Books
                    .AsNoTracking()
                    .Where(b => b.AuthorId == selectedAuthor.Id)
                    .OrderBy(b => b.Title)
                    .ToList();

                lstBooks.DataSource = books;
            }
            else
            {
                var books = _context.Books
                    .AsNoTracking()
                    .Include(b => b.Author)
                    .OrderBy(b => b.Title)
                    .ToList();

                lstBooks.DataSource = books;
            }
        }

     private void cmbAuthors_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void chkFilter_CheckedChanged(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void fileExitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void addAuthorMenuItem_Click(object sender, EventArgs e)
        {
            using var dlg = new InputDialogForm("Додавання автора", "Введіть ім'я автора:");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var author = new Author { Name = dlg.Value };
                _context.Authors.Add(author);
                _context.SaveChanges();
                LoadAuthors();
            }
        }

        private void editAuthorMenuItem_Click(object sender, EventArgs e)
        {
            var selected = cmbAuthors.SelectedItem as Author;
            if (selected == null)
            {
                MessageBox.Show("Оберіть автора для редагування.", "Автори та книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new InputDialogForm("Редагування автора", "Введіть ім'я автора:", selected.Name);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var author = _context.Authors.First(a => a.Id == selected.Id);
                author.Name = dlg.Value;
                _context.SaveChanges();
                LoadAuthors();
            }
        }

        private void deleteAuthorMenuItem_Click(object sender, EventArgs e)
        {
            var selected = cmbAuthors.SelectedItem as Author;
            if (selected == null)
            {
                MessageBox.Show("Оберіть автора для видалення.", "Автори та книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Ви дійсно бажаєте видалити автора?", "Автори та книги",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var author = _context.Authors.First(a => a.Id == selected.Id);
                _context.Authors.Remove(author);
                _context.SaveChanges();
                LoadAuthors();
            }
        }
      private void addBookMenuItem_Click(object sender, EventArgs e)
        {
            var selectedAuthor = cmbAuthors.SelectedItem as Author;
            if (selectedAuthor == null)
            {
                MessageBox.Show("Оберіть автора, якому належить книга.", "Автори та книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new InputDialogForm("Додавання книги", "Введіть назву книги:");
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var book = new Book { Title = dlg.Value, AuthorId = selectedAuthor.Id };
                _context.Books.Add(book);
                _context.SaveChanges();
                LoadBooks();
            }
        }

        private void editBookMenuItem_Click(object sender, EventArgs e)
        {
            var selected = lstBooks.SelectedItem as Book;
            if (selected == null)
            {
                MessageBox.Show("Оберіть книгу для редагування.", "Автори та книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new InputDialogForm("Редагування книги", "Введіть назву книги:", selected.Title);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                var book = _context.Books.First(b => b.Id == selected.Id);
                book.Title = dlg.Value;
                _context.SaveChanges();
                LoadBooks();
            }
        }

        private void deleteBookMenuItem_Click(object sender, EventArgs e)
        {
            var selected = lstBooks.SelectedItem as Book;
            if (selected == null)
            {
                MessageBox.Show("Оберіть книгу для видалення.", "Автори та книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Ви дійсно бажаєте видалити книгу?", "Автори та книги",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var book = _context.Books.First(b => b.Id == selected.Id);
                _context.Books.Remove(book);
                _context.SaveChanges();
                LoadBooks();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
