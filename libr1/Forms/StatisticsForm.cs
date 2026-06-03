using System;
using System.Linq;
using System.Windows.Forms;
using libr1.Controllers;

namespace libr1.Forms
{
    public partial class StatisticsForm : Form
    {
        private BookController _bookController;
        private LoanController _loanController;
        private ReaderController _readerController;  
        private TabControl _tabControl;
        private DataGridView _dgvPopularBooks;
        private DataGridView _dgvMonthlyStats;
        private DataGridView _dgvDebtors;

        
        public StatisticsForm(BookController bookController, LoanController loanController, ReaderController readerController)
        {
            _bookController = bookController;
            _loanController = loanController;
            _readerController = readerController;  

            this.Text = "Статистика библиотеки";
            this.Size = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            InitializeUI();
            LoadStatistics();
        }

        private void InitializeUI()
        {
            _tabControl = new TabControl { Dock = DockStyle.Fill };

            
            TabPage popularTab = new TabPage("Популярные книги");
            _dgvPopularBooks = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _dgvPopularBooks.Columns.Add("Title", "Название");
            _dgvPopularBooks.Columns.Add("Author", "Автор");
            _dgvPopularBooks.Columns.Add("LoansCount", "Кол-во выдач");
            popularTab.Controls.Add(_dgvPopularBooks);

            //  Активность по месяцам 
            TabPage activityTab = new TabPage("Активность по месяцам");
            _dgvMonthlyStats = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _dgvMonthlyStats.Columns.Add("Month", "Месяц");
            _dgvMonthlyStats.Columns.Add("LoansCount", "Выдано книг");
            _dgvMonthlyStats.Columns.Add("ReturnsCount", "Возвращено книг");
            _dgvMonthlyStats.Columns.Add("FinesTotal", "Штрафов (₽)");
            activityTab.Controls.Add(_dgvMonthlyStats);

            // Должники
            TabPage debtorsTab = new TabPage("Должники");
            _dgvDebtors = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _dgvDebtors.Columns.Add("ReaderName", "Читатель");
            _dgvDebtors.Columns.Add("Phone", "Телефон");
            _dgvDebtors.Columns.Add("TotalFine", "Сумма долга");
            debtorsTab.Controls.Add(_dgvDebtors);

            _tabControl.TabPages.Add(popularTab);
            _tabControl.TabPages.Add(activityTab);
            _tabControl.TabPages.Add(debtorsTab);

            this.Controls.Add(_tabControl);
        }

        private void LoadStatistics()
        {
            // Популярные книги
            var popularBooks = _bookController.Books
                .Select(b => new {
                    b.Title,
                    b.Author,
                    LoansCount = _loanController.Loans.Count(l => l.BookId == b.Id)
                })
                .OrderByDescending(x => x.LoansCount)
                .Take(10);

            foreach (var book in popularBooks)
                _dgvPopularBooks.Rows.Add(book.Title, book.Author, book.LoansCount);

            //  Статистика по месяцам 
            int currentYear = DateTime.Now.Year;
            string[] monthNames = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };

            for (int month = 1; month <= 12; month++)
            {
                int loansCount = _loanController.Loans.Count(l => l.LoanDate.Year == currentYear && l.LoanDate.Month == month);
                int returnsCount = _loanController.Loans.Count(l => l.ReturnDate.HasValue && l.ReturnDate.Value.Year == currentYear && l.ReturnDate.Value.Month == month);
                decimal finesTotal = _loanController.Loans.Where(l => l.ReturnDate.HasValue && l.ReturnDate.Value.Year == currentYear && l.ReturnDate.Value.Month == month).Sum(l => l.Fine);
                _dgvMonthlyStats.Rows.Add(monthNames[month - 1], loansCount, returnsCount, finesTotal);
            }

            // Должники
            var debtors = _loanController.Loans
                .Where(l => l.Fine > 0)
                .GroupBy(l => l.ReaderId)
                .Select(g => new { ReaderId = g.Key, TotalFine = g.Sum(l => l.Fine) })
                .OrderByDescending(x => x.TotalFine);

            foreach (var debtor in debtors)
            {
                var reader = _readerController.GetReaderById(debtor.ReaderId);
                if (reader != null)
                    _dgvDebtors.Rows.Add(reader.FullName, reader.Phone ?? "не указан", debtor.TotalFine);
            }
        }
    }
}