using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace libr1.Models
{
    public class Reader : ICloneable, INotifyPropertyChanged
    {
        private string _firstName;
        private string _lastName;
        private bool _isActive;
        private decimal _totalDebt;

        public int Id { get; set; }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); OnPropertyChanged(nameof(FullName)); }
        }

        public string MiddleName { get; set; }
        public DateTime Birthday { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PassportNumber { get; set; }
        public DateTime RegistrationDate { get; set; }

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; OnPropertyChanged(); }
        }

        public decimal TotalDebt
        {
            get => _totalDebt;
            set { _totalDebt = value; OnPropertyChanged(); }
        }

        public UserRole Role { get; set; } = UserRole.Reader;
        public string PasswordHash { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - Birthday.Year;
                if (Birthday.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public object Clone()
        {
            return new Reader
            {
                Id = this.Id,
                FirstName = this.FirstName,
                LastName = this.LastName,
                MiddleName = this.MiddleName,
                Birthday = this.Birthday,
                Phone = this.Phone,
                Email = this.Email,
                Address = this.Address,
                PassportNumber = this.PassportNumber,
                RegistrationDate = this.RegistrationDate,
                IsActive = this.IsActive,
                TotalDebt = this.TotalDebt,
                Role = this.Role,
                PasswordHash = this.PasswordHash
            };
        }
    }
}