using System;
using System.Collections.Generic;
using System.Linq;
using libr1.Models;

namespace libr1.Services
{
    public interface IFilterStrategy<T>
    {
        IEnumerable<T> Filter(IEnumerable<T> items);
        string Description { get; }
    }

    public class BookTitleFilter : IFilterStrategy<Book>
    {
        private readonly string _searchText;
        public BookTitleFilter(string searchText) => _searchText = searchText?.ToLower();
        public IEnumerable<Book> Filter(IEnumerable<Book> items) =>
            string.IsNullOrWhiteSpace(_searchText) ? items : items.Where(b => b.Title.ToLower().Contains(_searchText));
        public string Description => $"Название содержит: {_searchText}";
    }

    public class BookAuthorFilter : IFilterStrategy<Book>
    {
        private readonly string _searchText;
        public BookAuthorFilter(string searchText) => _searchText = searchText?.ToLower();
        public IEnumerable<Book> Filter(IEnumerable<Book> items) =>
            string.IsNullOrWhiteSpace(_searchText) ? items : items.Where(b => b.Author.ToLower().Contains(_searchText));
        public string Description => $"Автор: {_searchText}";
    }

    public class BookGenreFilter : IFilterStrategy<Book>
    {
        private readonly Genre _genre;
        public BookGenreFilter(Genre genre) => _genre = genre;
        public IEnumerable<Book> Filter(IEnumerable<Book> items) => items.Where(b => b.Genre == _genre);
        public string Description => $"Жанр: {_genre}";
    }

    public class BookAvailabilityFilter : IFilterStrategy<Book>
    {
        private readonly bool _availableOnly;
        public BookAvailabilityFilter(bool availableOnly) => _availableOnly = availableOnly;
        public IEnumerable<Book> Filter(IEnumerable<Book> items) => items.Where(b => !_availableOnly || b.IsAvailable);
        public string Description => _availableOnly ? "Только доступные" : "Все книги";
    }

    public class FilterContext<T>
    {
        private readonly List<IFilterStrategy<T>> _filters = new List<IFilterStrategy<T>>();

        public void AddFilter(IFilterStrategy<T> filter) => _filters.Add(filter);
        public void ClearFilters() => _filters.Clear();

        public IEnumerable<T> ApplyFilters(IEnumerable<T> items)
        {
            var result = items;
            foreach (var filter in _filters)
                result = filter.Filter(result);
            return result;
        }

        public string GetFilterDescription() =>
            !_filters.Any() ? "Без фильтров" : string.Join(" + ", _filters.Select(f => f.Description));
    }
}