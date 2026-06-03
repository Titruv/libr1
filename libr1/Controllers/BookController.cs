using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using libr1.Models;

namespace libr1.Controllers
{
    public class BookController
    {
        private BindingList<Book> _books;
        private readonly DataService _dataService;
        private int _nextId;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public BookController()
        {
            _books = new BindingList<Book>();
            _dataService = new DataService();
            LoadData();
            _books.ListChanged += (s, e) => OnDataChanged();
        }

        public BindingList<Book> Books => _books;
        public int TotalBooks => _books.Count;
        public int AvailableBooks => _books.Count(b => b.IsAvailable);
        public int LoanedBooks => _books.Count(b => b.Status == BookStatus.Loaned);

        private void LoadData()
        {
            try
            {
                var loaded = _dataService.LoadBooks();
                if (loaded != null && loaded.Any())
                {
                    _books.Clear();
                    foreach (var book in loaded)
                        _books.Add(book);
                    _nextId = _books.Max(b => b.Id) + 1;
                }
                else
                {
                    LoadSampleData();
                }
                OnStatusChanged($"Загружено {_books.Count} книг");
            }
            catch (Exception ex)
            {
                OnStatusChanged($"Ошибка загрузки: {ex.Message}");
                LoadSampleData();
            }
        }

        private void LoadSampleData()
        {
            _books.Add(new Book
            {
                Id = 1,
                Title = "Война и мир",
                Author = "Лев Толстой",
                ISBN = "978-5-17-118890-9",
                Year = 1869,
                Genre = Genre.Fiction,
                Publisher = "АСТ",
                Pages = 1300,
                Status = BookStatus.Available,
                TotalCopies = 5,
                AvailableCopies = 3,
                AddedDate = DateTime.Now.AddYears(-2)
            });
            _books.Add(new Book
            {
                Id = 2,
                Title = "Преступление и наказание",
                Author = "Фёдор Достоевский",
                ISBN = "978-5-17-118891-6",
                Year = 1866,
                Genre = Genre.Fiction,
                Publisher = "Азбука",
                Pages = 672,
                Status = BookStatus.Available,
                TotalCopies = 4,
                AvailableCopies = 2,
                AddedDate = DateTime.Now.AddYears(-1)
            });
            _books.Add(new Book
            {
                Id = 3,
                Title = "1984",
                Author = "Джордж Оруэлл",
                ISBN = "978-5-17-118892-3",
                Year = 1949,
                Genre = Genre.Fiction,
                Publisher = "Эксмо",
                Pages = 328,
                Status = BookStatus.Available,
                TotalCopies = 3,
                AvailableCopies = 3,
                AddedDate = DateTime.Now.AddMonths(-6)
            });
            _nextId = 4;
        }

        public void AddBook(Book book)
        {
            book.Id = _nextId++;
            book.AddedDate = DateTime.Now;
            _books.Add(book);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Добавлена книга: {book.Title}");
        }

        public void UpdateBook(Book book)
        {
            var index = _books.ToList().FindIndex(b => b.Id == book.Id);
            if (index >= 0)
            {
                _books[index] = book;
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Обновлена книга: {book.Title}");
            }
        }

        public void DeleteBook(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _books.Remove(book);
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Удалена книга: {book.Title}");
            }
        }

        public List<Book> SearchBooks(string searchText, Genre? genre = null, bool? availableOnly = null)
        {
            var query = _books.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(b =>
                    b.Title.ToLower().Contains(searchText) ||
                    b.Author.ToLower().Contains(searchText) ||
                    (b.ISBN?.Contains(searchText) ?? false));
            }

            if (genre.HasValue)
                query = query.Where(b => b.Genre == genre.Value);

            if (availableOnly.HasValue && availableOnly.Value)
                query = query.Where(b => b.IsAvailable);

            return query.ToList();
        }

        public Book GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public bool CanLoanBook(int bookId)
        {
            var book = GetBookById(bookId);
            return book != null && book.AvailableCopies > 0;
        }

        public void LoanBook(int bookId)
        {
            var book = GetBookById(bookId);
            if (book != null && book.AvailableCopies > 0)
            {
                book.AvailableCopies--;
                if (book.AvailableCopies == 0)
                    book.Status = BookStatus.Loaned;
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Выдана книга: {book.Title}");
            }
        }

        public void ReturnBook(int bookId)
        {
            var book = GetBookById(bookId);
            if (book != null)
            {
                book.AvailableCopies++;
                if (book.AvailableCopies > 0)
                    book.Status = BookStatus.Available;
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Возвращена книга: {book.Title}");
            }
        }

        public List<Book> GetPopularBooks(int count = 10)
        {
            
            return _books.OrderByDescending(b => b.TotalCopies - b.AvailableCopies).Take(count).ToList();
        }

        private void SaveData() => _dataService.SaveBooks(_books.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}