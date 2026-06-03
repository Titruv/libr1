using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using libr1.Models;

namespace libr1.Controllers
{
    public class DataService
    {
        private readonly string _dataFolder;
        private readonly string _booksFile;
        private readonly string _readersFile;
        private readonly string _loansFile;

        public DataService()
        {
            _dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "LibrarySystem");
            if (!Directory.Exists(_dataFolder))
                Directory.CreateDirectory(_dataFolder);

            _booksFile = Path.Combine(_dataFolder, "books.json");
            _readersFile = Path.Combine(_dataFolder, "readers.json");
            _loansFile = Path.Combine(_dataFolder, "loans.json");
        }

        private JsonSerializerOptions GetOptions()
        {
            return new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public List<Book> LoadBooks()
        {
            if (!File.Exists(_booksFile)) return null;
            var json = File.ReadAllText(_booksFile);
            return JsonSerializer.Deserialize<List<Book>>(json, GetOptions());
        }

        public void SaveBooks(List<Book> books)
        {
            var json = JsonSerializer.Serialize(books, GetOptions());
            File.WriteAllText(_booksFile, json);
        }

        public List<Reader> LoadReaders()
        {
            if (!File.Exists(_readersFile)) return null;
            var json = File.ReadAllText(_readersFile);
            return JsonSerializer.Deserialize<List<Reader>>(json, GetOptions());
        }

        public void SaveReaders(List<Reader> readers)
        {
            var json = JsonSerializer.Serialize(readers, GetOptions());
            File.WriteAllText(_readersFile, json);
        }

        public List<Loan> LoadLoans()
        {
            if (!File.Exists(_loansFile)) return null;
            var json = File.ReadAllText(_loansFile);
            return JsonSerializer.Deserialize<List<Loan>>(json, GetOptions());
        }

        public void SaveLoans(List<Loan> loans)
        {
            var json = JsonSerializer.Serialize(loans, GetOptions());
            File.WriteAllText(_loansFile, json);
        }

        public void Backup()
        {
            var backupFolder = Path.Combine(_dataFolder, "backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            Directory.CreateDirectory(backupFolder);

            if (File.Exists(_booksFile))
                File.Copy(_booksFile, Path.Combine(backupFolder, "books.json"));
            if (File.Exists(_readersFile))
                File.Copy(_readersFile, Path.Combine(backupFolder, "readers.json"));
            if (File.Exists(_loansFile))
                File.Copy(_loansFile, Path.Combine(backupFolder, "loans.json"));
        }
    }
}