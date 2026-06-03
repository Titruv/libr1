using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace libr1.Models
{
    public class Loan : ICloneable, INotifyPropertyChanged
    {
        private bool _isReturned;
        private decimal _fine;
        private DateTime? _returnDate;

        public int Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate
        {
            get => _returnDate;
            set { _returnDate = value; OnPropertyChanged(); }
        }

        public decimal Fine
        {
            get => _fine;
            set { _fine = value; OnPropertyChanged(); }
        }

        public bool IsReturned
        {
            get => _isReturned;
            set { _isReturned = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsOverdue)); }
        }

        public string Notes { get; set; }
        public int? LibrarianId { get; set; }

        public bool IsOverdue => !IsReturned && DateTime.Today > DueDate;

        public int DaysOverdue
        {
            get
            {
                if (!IsOverdue) return 0;
                return (DateTime.Today - DueDate).Days;
            }
        }

        public decimal CalculateFine(decimal finePerDay = 50)
        {
            if (!IsOverdue || IsReturned) return 0;
            return DaysOverdue * finePerDay;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public object Clone()
        {
            return new Loan
            {
                Id = this.Id,
                BookId = this.BookId,
                ReaderId = this.ReaderId,
                LoanDate = this.LoanDate,
                DueDate = this.DueDate,
                ReturnDate = this.ReturnDate,
                Fine = this.Fine,
                IsReturned = this.IsReturned,
                Notes = this.Notes,
                LibrarianId = this.LibrarianId
            };
        }
    }
}