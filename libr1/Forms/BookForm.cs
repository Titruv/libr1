using System;
using System.Windows.Forms;
using libr1.Controllers;
using libr1.Models;
using System.Drawing;

namespace libr1.Forms
{
    public partial class BookForm : Form
    {
        private BookController _controller;
        private Book _book;
        private bool _isEdit;

        private TextBox txtTitle, txtAuthor, txtISBN, txtPublisher, txtPages, txtTotalCopies;
        private NumericUpDown nudYear;
        private ComboBox cmbGenre;
        private RichTextBox rtbDescription;
        private Button btnSave, btnCancel;

        public BookForm(BookController controller, Book book = null)
        {
            _controller = controller;
            _book = book;
            _isEdit = book != null;
            InitializeUI();
            if (_isEdit) LoadBookData();
        }

        private void InitializeUI()
        {
            this.Text = _isEdit ? "Редактирование книги" : "Добавление книги";
            this.Size = new System.Drawing.Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainPanel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            mainPanel.ColumnCount = 2;
            mainPanel.RowCount = 11;

            for (int i = 0; i < 11; i++)
                mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

            
            txtTitle = new TextBox { Dock = DockStyle.Fill };
            txtAuthor = new TextBox { Dock = DockStyle.Fill };
            txtISBN = new TextBox { Dock = DockStyle.Fill };
            nudYear = new NumericUpDown { Minimum = 1000, Maximum = DateTime.Now.Year, Value = DateTime.Now.Year, Dock = DockStyle.Fill };
            cmbGenre = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGenre.Items.AddRange(Enum.GetNames(typeof(Genre)));
            cmbGenre.SelectedIndex = 0;
            txtPublisher = new TextBox { Dock = DockStyle.Fill };
            txtPages = new TextBox { Dock = DockStyle.Fill };
            txtTotalCopies = new TextBox { Dock = DockStyle.Fill };
            rtbDescription = new RichTextBox { Dock = DockStyle.Fill, Height = 80 };

            // Add controls to panel
            AddRow(mainPanel, 0, "Название:", txtTitle);
            AddRow(mainPanel, 1, "Автор:", txtAuthor);
            AddRow(mainPanel, 2, "ISBN:", txtISBN);
            AddRow(mainPanel, 3, "Год издания:", nudYear);
            AddRow(mainPanel, 4, "Жанр:", cmbGenre);
            AddRow(mainPanel, 5, "Издательство:", txtPublisher);
            AddRow(mainPanel, 6, "Количество страниц:", txtPages);
            AddRow(mainPanel, 7, "Всего экземпляров:", txtTotalCopies);

            mainPanel.Controls.Add(new Label { Text = "Описание:", AutoSize = true }, 0, 8);
            mainPanel.Controls.Add(rtbDescription, 1, 8);
            mainPanel.SetRowSpan(rtbDescription, 2);
            mainPanel.SetRowSpan(mainPanel.GetControlFromPosition(0, 8), 2);

            // Buttons
            var buttonPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill };
            btnSave = new Button { Text = "Сохранить", Size = new System.Drawing.Size(100, 30) };
            btnCancel = new Button { Text = "Отмена", Size = new System.Drawing.Size(100, 30) };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });
            mainPanel.Controls.Add(buttonPanel, 1, 10);
            mainPanel.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(mainPanel);
        }

        private void AddRow(TableLayoutPanel panel, int row, string labelText, Control control)
        {
            panel.Controls.Add(new Label { Text = labelText, AutoSize = true, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void LoadBookData()
        {
            txtTitle.Text = _book.Title;
            txtAuthor.Text = _book.Author;
            txtISBN.Text = _book.ISBN;
            nudYear.Value = _book.Year;
            cmbGenre.SelectedItem = _book.Genre.ToString();
            txtPublisher.Text = _book.Publisher;
            txtPages.Text = _book.Pages.ToString();
            txtTotalCopies.Text = _book.TotalCopies.ToString();
            rtbDescription.Text = _book.Description;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название книги", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора книги", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtTotalCopies.Text, out int totalCopies) || totalCopies <= 0)
            {
                MessageBox.Show("Введите корректное количество экземпляров", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var book = new Book
            {
                Id = _isEdit ? _book.Id : 0,
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                ISBN = txtISBN.Text,
                Year = (int)nudYear.Value,
                Genre = (Genre)Enum.Parse(typeof(Genre), cmbGenre.SelectedItem.ToString()),
                Publisher = txtPublisher.Text,
                Pages = int.TryParse(txtPages.Text, out int pages) ? pages : 0,
                Description = rtbDescription.Text,
                TotalCopies = totalCopies,
                AvailableCopies = _isEdit ? _book.AvailableCopies + (totalCopies - _book.TotalCopies) : totalCopies,
                AddedDate = _isEdit ? _book.AddedDate : DateTime.Now
            };

            if (_isEdit)
                _controller.UpdateBook(book);
            else
                _controller.AddBook(book);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}