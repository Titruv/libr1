using System;
using System.Collections.Generic;
using System.Linq;
using libr1.Models;

namespace libr1.Services
{
    public class StatisticsService
    {
        public class MonthlyStats
        {
            public int Month { get; set; }
            public int Year { get; set; }
            public int LoansCount { get; set; }
            public int ReturnsCount { get; set; }
            public decimal TotalFines { get; set; }
        }

        public List<MonthlyStats> GetMonthlyStatistics(List<Loan> loans, int year)
        {
            var stats = new List<MonthlyStats>();

            for (int month = 1; month <= 12; month++)
            {
                var monthLoans = loans.Where(l => l.LoanDate.Year == year && l.LoanDate.Month == month).Count();
                var monthReturns = loans.Where(l => l.ReturnDate.HasValue && l.ReturnDate.Value.Year == year && l.ReturnDate.Value.Month == month).Count();
                var monthFines = loans.Where(l => l.ReturnDate.HasValue && l.ReturnDate.Value.Year == year && l.ReturnDate.Value.Month == month).Sum(l => l.Fine);

                stats.Add(new MonthlyStats
                {
                    Month = month,
                    Year = year,
                    LoansCount = monthLoans,
                    ReturnsCount = monthReturns,
                    TotalFines = monthFines
                });
            }

            return stats;
        }

        public List<Book> GetMostPopularBooks(List<Loan> loans, List<Book> books, int count = 5)
        {
            var loanCounts = loans.GroupBy(l => l.BookId)
                .Select(g => new { BookId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count)
                .ToList();

            var popularBooks = new List<Book>();
            foreach (var item in loanCounts)
            {
                var book = books.FirstOrDefault(b => b.Id == item.BookId);
                if (book != null)
                    popularBooks.Add(book);
            }

            return popularBooks;
        }

        public List<Reader> GetTopDebtors(List<Loan> loans, List<Reader> readers, int count = 5)
        {
            var debtorIds = loans.Where(l => l.Fine > 0)
                .GroupBy(l => l.ReaderId)
                .Select(g => new { ReaderId = g.Key, TotalFine = g.Sum(l => l.Fine) })
                .OrderByDescending(x => x.TotalFine)
                .Take(count)
                .Select(x => x.ReaderId)
                .ToList();

            return readers.Where(r => debtorIds.Contains(r.Id)).ToList();
        }
    }
}