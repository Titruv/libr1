using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using libr1.Models;

namespace libr1.Services
{
    public class AuthService
    {
        private List<User> _users;
        private User _currentUser;
        private readonly string _usersFile;

        public AuthService()
        {
            _users = new List<User>();
            _usersFile = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "LibrarySystem", "users.json");
            LoadUsers();
            if (!_users.Any())
                CreateDefaultAdmin();
        }

        private void LoadUsers()
        {
            if (System.IO.File.Exists(_usersFile))
            {
                var json = System.IO.File.ReadAllText(_usersFile);
                _users = System.Text.Json.JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
        }

        private void SaveUsers()
        {
            var json = System.Text.Json.JsonSerializer.Serialize(_users);
            System.IO.File.WriteAllText(_usersFile, json);
        }

        private void CreateDefaultAdmin()
        {
            _users.Add(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = HashPassword("admin123"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.Now,
                IsActive = true
            });
            _users.Add(new User
            {
                Id = 2,
                Username = "librarian",
                PasswordHash = HashPassword("lib123"),
                Role = UserRole.Librarian,
                CreatedAt = DateTime.Now,
                IsActive = true
            });
            SaveUsers();
        }

        public string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public bool Login(string username, string password)
        {
            var hash = HashPassword(password);
            var user = _users.FirstOrDefault(u => u.Username == username && u.PasswordHash == hash && u.IsActive);

            if (user != null)
            {
                _currentUser = user;
                user.LastLogin = DateTime.Now;
                SaveUsers();
                return true;
            }
            return false;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public User GetCurrentUser() => _currentUser;

        public bool IsAuthenticated() => _currentUser != null;

        public bool HasRole(UserRole role) => _currentUser != null && _currentUser.Role == role;

        public bool HasAnyRole(params UserRole[] roles) => _currentUser != null && roles.Contains(_currentUser.Role);

        public UserRole? GetCurrentRole() => _currentUser?.Role;

        public bool RegisterReader(Reader reader, string password)
        {
            if (_users.Any(u => u.Username == reader.Email))
                return false;

            var user = new User
            {
                Id = _users.Any() ? _users.Max(u => u.Id) + 1 : 1,
                Username = reader.Email,
                PasswordHash = HashPassword(password),
                Role = UserRole.Reader,
                ReaderId = reader.Id,
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            _users.Add(user);
            SaveUsers();
            return true;
        }

        public bool ChangePassword(string username, string oldPassword, string newPassword)
        {
            var user = _users.FirstOrDefault(u => u.Username == username);
            if (user == null || user.PasswordHash != HashPassword(oldPassword))
                return false;

            user.PasswordHash = HashPassword(newPassword);
            SaveUsers();
            return true;
        }

        public List<User> GetAllUsers() => _users.ToList();
    }
}