using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using libr1.Models;

namespace libr1.Controllers
{
    public class LoanController
    {
        private BindingList<Loan> _loans;
        private readonly DataService _dataService;
        private readonly BookController _bookController;
        private readonly ReaderController _readerController;
        private int _nextId;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public LoanController(BookController bookController, ReaderController readerController)
        {
            _loans = new BindingList<Loan>();
            _dataService = new DataService();
            _bookController = bookController;
            _readerController = readerController;
            LoadData();
        }

        public BindingList<Loan> Loans => _loans;
        public int ActiveLoans => _loans.Count(l => !l.IsReturned);
        public int OverdueLoans => _loans.Count(l => l.IsOverdue);

        private void LoadData()
        {
            try
            {
                var loaded = _dataService.LoadLoans();
                if (loaded != null && loaded.Any())
                {
                    _loans.Clear();
                    foreach (var loan in loaded)
                        _loans.Add(loan);
                    _nextId = _loans.Any() ? _loans.Max(l => l.Id) + 1 : 1;
                }
            }
            catch (Exception ex)
            {
                OnStatusChanged($"Ошибка загрузки: {ex.Message}");
            }
        }

        public bool IssueBook(int bookId, int readerId, int daysToReturn = 14)
        {
            if (!_bookController.CanLoanBook(bookId))
            {
                OnStatusChanged("Книга недоступна для выдачи");
                return false;
            }

            var reader = _readerController.GetReaderById(readerId);
            if (reader == null || !reader.IsActive)
            {
                OnStatusChanged("Читатель не найден или неактивен");
                return false;
            }

            if (reader.TotalDebt > 0)
            {
                OnStatusChanged($"У читателя есть долг: {reader.TotalDebt:C}");
                return false;
            }

            var loan = new Loan
            {
                Id = _nextId++,
                BookId = bookId,
                ReaderId = readerId,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(daysToReturn),
                IsReturned = false
            };

            _loans.Add(loan);
            _bookController.LoanBook(bookId);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Выдана книга {_bookController.GetBookById(bookId)?.Title} читателю {reader.FullName}");
            return true;
        }

        public bool ReturnBook(int loanId, decimal finePerDay = 50)
        {
            var loan = _loans.FirstOrDefault(l => l.Id == loanId);
            if (loan == null || loan.IsReturned) return false;

            loan.ReturnDate = DateTime.Now;
            loan.IsReturned = true;

            
            if (loan.IsOverdue)
            {
                loan.Fine = loan.CalculateFine(finePerDay);
                _readerController.UpdateDebt(loan.ReaderId, loan.Fine);
            }

            _bookController.ReturnBook(loan.BookId);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Возвращена книга, штраф: {loan.Fine:C}");
            return true;
        }

        public List<Loan> GetLoansByReader(int readerId)
        {
            return _loans.Where(l => l.ReaderId == readerId).OrderByDescending(l => l.LoanDate).ToList();
        }

        public List<Loan> GetLoansByBook(int bookId)
        {
            return _loans.Where(l => l.BookId == bookId).OrderByDescending(l => l.LoanDate).ToList();
        }

        public List<Loan> GetActiveLoans()
        {
            return _loans.Where(l => !l.IsReturned).ToList();
        }

        public List<Loan> GetOverdueLoans()
        {
            return _loans.Where(l => l.IsOverdue).ToList();
        }

        public List<Loan> GetLoansByDateRange(DateTime start, DateTime end)
        {
            return _loans.Where(l => l.LoanDate >= start && l.LoanDate <= end).ToList();
        }

        public Loan GetLoanById(int id) => _loans.FirstOrDefault(l => l.Id == id);

        public void SaveData() => _dataService.SaveLoans(_loans.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}