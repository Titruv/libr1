using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using libr1.Controllers;
using libr1.Models;
using libr1.Services;

namespace libr1.Forms
{
    public partial class MainForm : Form
    {
        private BookController _bookController;
        private ReaderController _readerController;
        private LoanController _loanController;
        private UndoManager _undoManager;
        private AuthService _authService;
        private ReportService _reportService;
        private UserRole? _currentRole;

        private TabControl _tabControl;
        private DataGridView _dgvBooks;
        private DataGridView _dgvReaders;
        private DataGridView _dgvLoans;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel;
        private ToolStrip _toolStrip;
        private ToolStripLabel _lblUserInfo;

        public MainForm()
        {
            try
            {
                InitializeControllers();

                _authService = new AuthService();
                _reportService = new ReportService();

                if (!ShowLoginDialog())
                {
                    Environment.Exit(0);
                    return;
                }

                InitializeUI();
                LoadData();
                ApplyRolePermissions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}\n\n{ex.StackTrace}",
                    "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeControllers()
        {
            _bookController = new BookController();
            _readerController = new ReaderController();
            _loanController = new LoanController(_bookController, _readerController);
            _undoManager = new UndoManager();

            _bookController.StatusChanged += (s, msg) => UpdateStatus(msg);
            _readerController.StatusChanged += (s, msg) => UpdateStatus(msg);
            _loanController.StatusChanged += (s, msg) => UpdateStatus(msg);
            _bookController.DataChanged += (s, e) => RefreshAllData();
            _readerController.DataChanged += (s, e) => RefreshAllData();
            _loanController.DataChanged += (s, e) => RefreshAllData();
        }

        private bool ShowLoginDialog()
        {
            LoginForm loginForm = new LoginForm(_authService);
            if (loginForm.ShowDialog() == DialogResult.OK && loginForm.IsAuthenticated)
            {
                _currentRole = _authService.GetCurrentRole();
                return true;
            }
            return false;
        }

        private void ApplyRolePermissions()
        {
            if (_currentRole == UserRole.Admin)
            {
                UpdateStatus("Вы вошли как Администратор - полный доступ");
            }
            else if (_currentRole == UserRole.Librarian)
            {
                UpdateStatus("Вы вошли как Библиотекарь - доступ к выдаче книг");
                
            }
            else if (_currentRole == UserRole.Reader)
            {
                UpdateStatus("Вы вошли как Читатель - только просмотр");
                
                DisableEditingForReader();
            }
        }

        private void DisableEditingForReader()
        {
            foreach (ToolStripItem item in _toolStrip.Items)
            {
                if (item.Text == "Добавить книгу" || item.Text == "Добавить читателя" ||
                    item.Text == "Выдать книгу" || item.Text == "Отменить" || item.Text == "Повторить")
                {
                    item.Enabled = false;
                }
            }
        }

        private void InitializeUI()
        {
            this.Text = "Система управления библиотекой";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            _toolStrip = new ToolStrip();
            _toolStrip.Height = 40;

            // Кнопки
            ToolStripButton btnAddBook = new ToolStripButton("Добавить книгу");
            ToolStripButton btnAddReader = new ToolStripButton("Добавить читателя");
            ToolStripButton btnIssueBook = new ToolStripButton("Выдать книгу");
            ToolStripButton btnStatistics = new ToolStripButton("Статистика");
            ToolStripButton btnUndo = new ToolStripButton("Отменить (Ctrl+Z)");
            ToolStripButton btnRedo = new ToolStripButton("Повторить (Ctrl+Y)");
            ToolStripButton btnBackup = new ToolStripButton("Резервная копия");

            // Кнопки отчетов
            ToolStripButton btnReportBooks = new ToolStripButton("Отчет: Книги PDF");
            ToolStripButton btnReportReaders = new ToolStripButton("Отчет: Читатели PDF");
            ToolStripButton btnReportOverdue = new ToolStripButton("Отчет: Просроченные PDF");

            // Информация о пользователе
            string userInfo = _authService.GetCurrentUser() != null ?
                $"{_authService.GetCurrentUser().Username} ({_authService.GetCurrentUser().GetRoleName()})" : "Гость";
            _lblUserInfo = new ToolStripLabel($"👤 {userInfo}");

            ToolStripSeparator sep1 = new ToolStripSeparator();
            ToolStripSeparator sep2 = new ToolStripSeparator();
            ToolStripSeparator sep3 = new ToolStripSeparator();

            // Назначение обработчиков
            btnAddBook.Click += (s, e) => { SaveCurrentStateForUndo(); OpenBookForm(null); };
            btnAddReader.Click += (s, e) => { SaveCurrentStateForUndo(); OpenReaderForm(null); };
            btnIssueBook.Click += (s, e) => OpenLoanForm();
            btnStatistics.Click += (s, e) => OpenStatisticsForm();
            btnUndo.Click += (s, e) => Undo();
            btnRedo.Click += (s, e) => Redo();
            btnBackup.Click += (s, e) => CreateBackup();
            btnReportBooks.Click += (s, e) => ExportBooksToPdf();
            btnReportReaders.Click += (s, e) => ExportReadersToPdf();
            btnReportOverdue.Click += (s, e) => ExportOverdueToPdf();

            _toolStrip.Items.AddRange(new ToolStripItem[] {
                btnAddBook, btnAddReader, btnIssueBook, sep1,
                btnStatistics, btnUndo, btnRedo, sep2,
                btnReportBooks, btnReportReaders, btnReportOverdue, sep3,
                btnBackup, _lblUserInfo
            });

            _tabControl = new TabControl { Dock = DockStyle.Fill };

            // книги
            TabPage booksTab = new TabPage("Книги");
            _dgvBooks = CreateDataGridView();
            SetupBooksGridView();

            Panel booksPanel = new Panel { Dock = DockStyle.Fill };
            booksPanel.Controls.Add(_dgvBooks);

            Panel booksSearchPanel = CreateSearchPanelForBooks();
            booksSearchPanel.Dock = DockStyle.Top;
            booksPanel.Controls.Add(booksSearchPanel);
            booksTab.Controls.Add(booksPanel);

            //читатели
            TabPage readersTab = new TabPage("Читатели");
            _dgvReaders = CreateDataGridView();
            SetupReadersGridView();

            Panel readersPanel = new Panel { Dock = DockStyle.Fill };
            readersPanel.Controls.Add(_dgvReaders);

            Panel readersSearchPanel = CreateSearchPanelForReaders();
            readersSearchPanel.Dock = DockStyle.Top;
            readersPanel.Controls.Add(readersSearchPanel);
            readersTab.Controls.Add(readersPanel);

            //Выдача книг
            TabPage loansTab = new TabPage("Выдача книг");
            _dgvLoans = CreateDataGridView();
            SetupLoansGridView();
            loansTab.Controls.Add(_dgvLoans);

            _tabControl.TabPages.Add(booksTab);
            _tabControl.TabPages.Add(readersTab);
            _tabControl.TabPages.Add(loansTab);

            _statusStrip = new StatusStrip();
            _statusLabel = new ToolStripStatusLabel("Готов к работе");
            _statusStrip.Items.Add(_statusLabel);

            this.Controls.Add(_toolStrip);
            this.Controls.Add(_tabControl);
            this.Controls.Add(_statusStrip);

            _toolStrip.Top = 0;
            _tabControl.Top = 40;
            _tabControl.Height = this.ClientSize.Height - 80;
            _statusStrip.Top = this.ClientSize.Height - 30;

            
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Z)
                Undo();
            else if (e.Control && e.KeyCode == Keys.Y)
                Redo();
        }

        private void SaveCurrentStateForUndo()
        {
            _undoManager.SaveState(
                _bookController.Books.ToList(),
                _readerController.Readers.ToList(),
                _loanController.Loans.ToList()
            );
        }

        private void Undo()
        {
            if (!_undoManager.CanUndo)
            {
                UpdateStatus("Нет действий для отмены");
                return;
            }

            var state = _undoManager.Undo(
                _bookController.Books.ToList(),
                _readerController.Readers.ToList(),
                _loanController.Loans.ToList()
            );

            if (state != null)
            {
                RestoreState(state);
                UpdateStatus("Отмена последнего действия");
            }
        }

        private void Redo()
        {
            if (!_undoManager.CanRedo)
            {
                UpdateStatus("Нет действий для повтора");
                return;
            }

            var state = _undoManager.Redo();
            if (state != null)
            {
                RestoreState(state);
                UpdateStatus("Повтор действия");
            }
        }

        private void RestoreState(LibraryMemento state)
        {
            _bookController.Books.Clear();
            foreach (var book in state.Books)
                _bookController.Books.Add(book);

            _readerController.Readers.Clear();
            foreach (var reader in state.Readers)
                _readerController.Readers.Add(reader);

            _loanController.Loans.Clear();
            foreach (var loan in state.Loans)
                _loanController.Loans.Add(loan);

            RefreshAllData();
        }

        private void ExportBooksToPdf()
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PDF файлы|*.pdf",
                DefaultExt = "pdf",
                FileName = $"Books_Report_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _reportService.GenerateBooksReport(_bookController.Books.ToList(), dialog.FileName);
                    UpdateStatus($"Отчет сохранен: {dialog.FileName}");
                    MessageBox.Show("Отчет по книгам успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportReadersToPdf()
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PDF файлы|*.pdf",
                DefaultExt = "pdf",
                FileName = $"Readers_Report_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _reportService.GenerateReadersReport(_readerController.Readers.ToList(), dialog.FileName);
                    UpdateStatus($"Отчет сохранен: {dialog.FileName}");
                    MessageBox.Show("Отчет по читателям успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportOverdueToPdf()
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "PDF файлы|*.pdf",
                DefaultExt = "pdf",
                FileName = $"Overdue_Report_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _reportService.GenerateOverdueLoansReport(
                        _loanController.Loans.ToList(),
                        _bookController.Books.ToList(),
                        _readerController.Readers.ToList(),
                        dialog.FileName);
                    UpdateStatus($"Отчет сохранен: {dialog.FileName}");
                    MessageBox.Show("Отчет по просроченным книгам успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private DataGridView CreateDataGridView()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.CellDoubleClick += (s, e) => EditSelectedItem();
            return dgv;
        }

        private void SetupBooksGridView()
        {
            _dgvBooks.Columns.Clear();
            _dgvBooks.Columns.Add("Id", "ID");
            _dgvBooks.Columns.Add("Title", "Название");
            _dgvBooks.Columns.Add("Author", "Автор");
            _dgvBooks.Columns.Add("Genre", "Жанр");
            _dgvBooks.Columns.Add("Year", "Год");
            _dgvBooks.Columns.Add("TotalCopies", "Всего");
            _dgvBooks.Columns.Add("AvailableCopies", "Доступно");
            _dgvBooks.Columns.Add("Status", "Статус");
        }

        private void SetupReadersGridView()
        {
            _dgvReaders.Columns.Clear();
            _dgvReaders.Columns.Add("Id", "ID");
            _dgvReaders.Columns.Add("FullName", "ФИО");
            _dgvReaders.Columns.Add("Phone", "Телефон");
            _dgvReaders.Columns.Add("Email", "Email");
            _dgvReaders.Columns.Add("RegistrationDate", "Дата регистрации");
            _dgvReaders.Columns.Add("TotalDebt", "Долг");
            _dgvReaders.Columns.Add("IsActive", "Активен");
        }

        private void SetupLoansGridView()
        {
            _dgvLoans.Columns.Clear();
            _dgvLoans.Columns.Add("Id", "ID");
            _dgvLoans.Columns.Add("BookTitle", "Книга");
            _dgvLoans.Columns.Add("ReaderName", "Читатель");
            _dgvLoans.Columns.Add("LoanDate", "Дата выдачи");
            _dgvLoans.Columns.Add("DueDate", "Срок возврата");
            _dgvLoans.Columns.Add("ReturnDate", "Дата возврата");
            _dgvLoans.Columns.Add("Fine", "Штраф");
            _dgvLoans.Columns.Add("IsOverdue", "Просрочена");
        }

        private Panel CreateSearchPanelForBooks()
        {
            Panel panel = new Panel { Height = 40, Dock = DockStyle.Top };

            Label lblSearch = new Label { Text = "Поиск:", Location = new Point(10, 10), AutoSize = true };
            TextBox txtSearch = new TextBox { Width = 200, Location = new Point(60, 8) };
            txtSearch.TextChanged += (s, e) => SearchBooks(txtSearch.Text);

            panel.Controls.Add(lblSearch);
            panel.Controls.Add(txtSearch);
            return panel;
        }

        private Panel CreateSearchPanelForReaders()
        {
            Panel panel = new Panel { Height = 40, Dock = DockStyle.Top };

            Label lblSearch = new Label { Text = "Поиск читателя:", Location = new Point(10, 10), AutoSize = true };
            TextBox txtSearch = new TextBox { Width = 250, Location = new Point(120, 8) };
            txtSearch.TextChanged += (s, e) => SearchReaders(txtSearch.Text);

            panel.Controls.Add(lblSearch);
            panel.Controls.Add(txtSearch);
            return panel;
        }

        private void LoadData()
        {
            RefreshBooksGrid();
            RefreshReadersGrid();
            RefreshLoansGrid();
            UpdateStatus($"Загружено {_bookController.TotalBooks} книг, {_readerController.TotalReaders} читателей");
        }

        private void RefreshAllData()
        {
            RefreshBooksGrid();
            RefreshReadersGrid();
            RefreshLoansGrid();
        }

        private void RefreshBooksGrid()
        {
            _dgvBooks.Rows.Clear();
            foreach (var book in _bookController.Books)
            {
                _dgvBooks.Rows.Add(book.Id, book.Title, book.Author, book.Genre, book.Year,
                    book.TotalCopies, book.AvailableCopies, GetStatusText(book.Status));
            }
        }

        private void RefreshReadersGrid()
        {
            _dgvReaders.Rows.Clear();
            foreach (var reader in _readerController.Readers)
            {
                _dgvReaders.Rows.Add(reader.Id, reader.FullName, reader.Phone, reader.Email,
                    reader.RegistrationDate.ToShortDateString(), reader.TotalDebt, reader.IsActive ? "Да" : "Нет");
            }
        }

        private void RefreshLoansGrid()
        {
            _dgvLoans.Rows.Clear();
            foreach (var loan in _loanController.Loans)
            {
                var book = _bookController.GetBookById(loan.BookId);
                var reader = _readerController.GetReaderById(loan.ReaderId);
                _dgvLoans.Rows.Add(loan.Id, book?.Title ?? "Не найдено", reader?.FullName ?? "Не найден",
                    loan.LoanDate.ToShortDateString(), loan.DueDate.ToShortDateString(),
                    loan.ReturnDate?.ToShortDateString() ?? "", loan.Fine, loan.IsOverdue);
            }
        }

        private void SearchBooks(string searchText, Genre? genre = null, bool? availableOnly = null)
        {
            var results = _bookController.SearchBooks(searchText, genre, availableOnly);
            _dgvBooks.Rows.Clear();
            foreach (var book in results)
            {
                _dgvBooks.Rows.Add(book.Id, book.Title, book.Author, book.Genre, book.Year,
                    book.TotalCopies, book.AvailableCopies, GetStatusText(book.Status));
            }
            UpdateStatus($"Найдено {results.Count} книг");
        }

        private void SearchReaders(string searchText)
        {
            var results = _readerController.SearchReaders(searchText);
            _dgvReaders.Rows.Clear();
            foreach (var reader in results)
            {
                _dgvReaders.Rows.Add(reader.Id, reader.FullName, reader.Phone, reader.Email,
                    reader.RegistrationDate.ToShortDateString(), reader.TotalDebt, reader.IsActive ? "Да" : "Нет");
            }
            UpdateStatus($"Найдено {results.Count} читателей");
        }

        private string GetStatusText(BookStatus status)
        {
            switch (status)
            {
                case BookStatus.Available: return "Доступна";
                case BookStatus.Loaned: return "Выдана";
                case BookStatus.Reserved: return "Зарезервирована";
                case BookStatus.Lost: return "Потеряна";
                default: return "Неизвестно";
            }
        }

        private void OpenBookForm(Book book)
        {
            BookForm form = new BookForm(_bookController, book);
            form.ShowDialog();
            RefreshBooksGrid();
        }

        private void OpenReaderForm(Reader reader)
        {
            ReaderForm form = new ReaderForm(_readerController, reader);
            form.ShowDialog();
            RefreshReadersGrid();
        }

        private void OpenLoanForm()
        {
            if (_dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите книгу для выдачи", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int bookId = (int)_dgvBooks.SelectedRows[0].Cells["Id"].Value;
            SaveCurrentStateForUndo();
            LoanForm form = new LoanForm(_bookController, _readerController, _loanController, bookId);
            form.ShowDialog();
            RefreshLoansGrid();
            RefreshBooksGrid();
        }

        private void OpenStatisticsForm()
        {
            StatisticsForm form = new StatisticsForm(_bookController, _loanController, _readerController);
            form.ShowDialog();
        }

        private void EditSelectedItem()
        {
            if (_currentRole == UserRole.Reader) return;

            if (_tabControl.SelectedTab.Text == "Книги" && _dgvBooks.SelectedRows.Count > 0)
            {
                int id = (int)_dgvBooks.SelectedRows[0].Cells["Id"].Value;
                var book = _bookController.GetBookById(id);
                SaveCurrentStateForUndo();
                OpenBookForm(book);
            }
            else if (_tabControl.SelectedTab.Text == "Читатели" && _dgvReaders.SelectedRows.Count > 0)
            {
                int id = (int)_dgvReaders.SelectedRows[0].Cells["Id"].Value;
                var reader = _readerController.GetReaderById(id);
                SaveCurrentStateForUndo();
                OpenReaderForm(reader);
            }
        }

        private void CreateBackup()
        {
            DataService dataService = new DataService();
            dataService.Backup();
            UpdateStatus("Создана резервная копия данных");
        }

        private void UpdateStatus(string message)
        {
            _statusLabel.Text = message;
        }
    }
}