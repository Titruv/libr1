using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace libr1.Models
{
    public class Book : ICloneable, INotifyPropertyChanged
    {
        private string _title;
        private string _author;
        private BookStatus _status;
        private int _availableCopies;

        public int Id { get; set; }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Author
        {
            get => _author;
            set { _author = value; OnPropertyChanged(); }
        }

        public string ISBN { get; set; }
        public int Year { get; set; }
        public Genre Genre { get; set; }
        public string Publisher { get; set; }
        public int Pages { get; set; }
        public string Description { get; set; }

        public BookStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public int TotalCopies { get; set; }

        public int AvailableCopies
        {
            get => _availableCopies;
            set { _availableCopies = value; OnPropertyChanged(); }
        }

        public DateTime AddedDate { get; set; }
        public string CoverImagePath { get; set; }

        public bool IsAvailable => AvailableCopies > 0;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public object Clone()
        {
            return new Book
            {
                Id = this.Id,
                Title = this.Title,
                Author = this.Author,
                ISBN = this.ISBN,
                Year = this.Year,
                Genre = this.Genre,
                Publisher = this.Publisher,
                Pages = this.Pages,
                Description = this.Description,
                Status = this.Status,
                TotalCopies = this.TotalCopies,
                AvailableCopies = this.AvailableCopies,
                AddedDate = this.AddedDate,
                CoverImagePath = this.CoverImagePath
            };
        }

        public override string ToString() => $"{Title} - {Author}";
    }
}