using System;
using System.Linq;
using System.Windows.Forms;
using libr1.Controllers;
using libr1.Models;

namespace libr1.Forms
{
    public partial class LoanForm : Form
    {
        private BookController _bookController;
        private ReaderController _readerController;
        private LoanController _loanController;
        private int _bookId;

        private ComboBox cmbReaders;
        private NumericUpDown nudDays;
        private Button btnIssue, btnCancel;
        private Label lblBookInfo;

        public LoanForm(BookController bookController, ReaderController readerController, LoanController loanController, int bookId)
        {
            _bookController = bookController;
            _readerController = readerController;
            _loanController = loanController;
            _bookId = bookId;
            InitializeUI();
            LoadReaders();
            DisplayBookInfo();
        }

        private void InitializeUI()
        {
            this.Text = "Выдача книги";
            this.Size = new System.Drawing.Size(450, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            var mainPanel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            mainPanel.ColumnCount = 2;
            mainPanel.RowCount = 5;

            lblBookInfo = new Label { AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) };
            cmbReaders = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            nudDays = new NumericUpDown { Minimum = 1, Maximum = 60, Value = 14, Dock = DockStyle.Fill };

            mainPanel.Controls.Add(new Label { Text = "Книга:", AutoSize = true }, 0, 0);
            mainPanel.Controls.Add(lblBookInfo, 1, 0);
            mainPanel.Controls.Add(new Label { Text = "Читатель:", AutoSize = true }, 0, 1);
            mainPanel.Controls.Add(cmbReaders, 1, 1);
            mainPanel.Controls.Add(new Label { Text = "Срок (дней):", AutoSize = true }, 0, 2);
            mainPanel.Controls.Add(nudDays, 1, 2);

            var buttonPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, Margin = new Padding(0, 20, 0, 0) };
            btnIssue = new Button { Text = "Выдать", Size = new System.Drawing.Size(100, 30) };
            btnCancel = new Button { Text = "Отмена", Size = new System.Drawing.Size(100, 30) };
            btnIssue.Click += BtnIssue_Click;
            btnCancel.Click += (s, e) => Close();
            buttonPanel.Controls.AddRange(new Control[] { btnIssue, btnCancel });
            mainPanel.Controls.Add(buttonPanel, 1, 3);
            mainPanel.SetColumnSpan(buttonPanel, 2);

            this.Controls.Add(mainPanel);
        }

        private void LoadReaders()
        {
            cmbReaders.DisplayMember = "FullName";
            cmbReaders.ValueMember = "Id";
            foreach (var reader in _readerController.Readers.Where(r => r.IsActive))
                cmbReaders.Items.Add(reader);
            if (cmbReaders.Items.Count > 0)
                cmbReaders.SelectedIndex = 0;
        }

        private void DisplayBookInfo()
        {
            var book = _bookController.GetBookById(_bookId);
            lblBookInfo.Text = book != null ? $"{book.Title} - {book.Author}" : "Книга не найдена";
        }

        private void BtnIssue_Click(object sender, EventArgs e)
        {
            if (cmbReaders.SelectedItem == null)
            {
                MessageBox.Show("Выберите читателя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var reader = (Reader)cmbReaders.SelectedItem;
            var success = _loanController.IssueBook(_bookId, reader.Id, (int)nudDays.Value);

            if (success)
            {
                MessageBox.Show($"Книга выдана читателю {reader.FullName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Не удалось выдать книгу. Проверьте доступность и долги читателя.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}