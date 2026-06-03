using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using libr1.Models;

namespace libr1.Controllers
{
    public class ReaderController
    {
        private BindingList<Reader> _readers;
        private readonly DataService _dataService;
        private int _nextId;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public ReaderController()
        {
            _readers = new BindingList<Reader>();
            _dataService = new DataService();
            LoadData();
        }

        public BindingList<Reader> Readers => _readers;
        public int TotalReaders => _readers.Count;
        public int ActiveReaders => _readers.Count(r => r.IsActive);
        public int Debtors => _readers.Count(r => r.TotalDebt > 0);

        private void LoadData()
        {
            try
            {
                var loaded = _dataService.LoadReaders();
                if (loaded != null && loaded.Any())
                {
                    _readers.Clear();
                    foreach (var reader in loaded)
                        _readers.Add(reader);
                    _nextId = _readers.Max(r => r.Id) + 1;
                }
                else
                {
                    LoadSampleData();
                }
            }
            catch (Exception ex)
            {
                OnStatusChanged($"Ошибка загрузки: {ex.Message}");
                LoadSampleData();
            }
        }

        private void LoadSampleData()
        {
            _readers.Add(new Reader
            {
                Id = 1,
                FirstName = "Иван",
                LastName = "Петров",
                MiddleName = "Сергеевич",
                Birthday = new DateTime(1990, 5, 15),
                Phone = "+7-999-123-45-67",
                Email = "ivan@example.com",
                Address = "ул. Ленина, д. 1",
                PassportNumber = "1234 567890",
                RegistrationDate = DateTime.Now.AddMonths(-3),
                IsActive = true
            });
            _readers.Add(new Reader
            {
                Id = 2,
                FirstName = "Мария",
                LastName = "Иванова",
                MiddleName = "Алексеевна",
                Birthday = new DateTime(1995, 8, 22),
                Phone = "+7-999-765-43-21",
                Email = "maria@example.com",
                Address = "ул. Пушкина, д. 10",
                PassportNumber = "5678 123456",
                RegistrationDate = DateTime.Now.AddMonths(-1),
                IsActive = true
            });
            _nextId = 3;
        }

        public void AddReader(Reader reader)
        {
            reader.Id = _nextId++;
            reader.RegistrationDate = DateTime.Now;
            _readers.Add(reader);
            SaveData();
            OnDataChanged();
            OnStatusChanged($"Добавлен читатель: {reader.FullName}");
        }

        public void UpdateReader(Reader reader)
        {
            var index = _readers.ToList().FindIndex(r => r.Id == reader.Id);
            if (index >= 0)
            {
                _readers[index] = reader;
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Обновлён читатель: {reader.FullName}");
            }
        }

        public void DeleteReader(int id)
        {
            var reader = _readers.FirstOrDefault(r => r.Id == id);
            if (reader != null)
            {
                _readers.Remove(reader);
                SaveData();
                OnDataChanged();
                OnStatusChanged($"Удалён читатель: {reader.FullName}");
            }
        }

        public List<Reader> SearchReaders(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return _readers.ToList();

            searchText = searchText.ToLower();
            return _readers.Where(r =>
                r.FirstName.ToLower().Contains(searchText) ||
                r.LastName.ToLower().Contains(searchText) ||
                (r.Phone?.Contains(searchText) ?? false) ||
                (r.Email?.Contains(searchText) ?? false)).ToList();
        }

        public Reader GetReaderById(int id) => _readers.FirstOrDefault(r => r.Id == id);

        public void UpdateDebt(int readerId, decimal amount)
        {
            var reader = GetReaderById(readerId);
            if (reader != null)
            {
                reader.TotalDebt += amount;
                SaveData();
                OnDataChanged();
            }
        }

        private void SaveData() => _dataService.SaveReaders(_readers.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}