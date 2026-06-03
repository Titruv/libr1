using System;

namespace libr1.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public int? ReaderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastLogin { get; set; }
        public bool IsActive { get; set; } = true;

        public string GetRoleName()
        {
            switch (Role)
            {
                case UserRole.Admin: return "Администратор";
                case UserRole.Librarian: return "Библиотекарь";
                case UserRole.Reader: return "Читатель";
                default: return "Неизвестно";
            }
        }
    }
}