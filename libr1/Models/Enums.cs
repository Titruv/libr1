using System;

namespace libr1.Models
{
    public enum BookStatus
    {
        Available,
        Loaned,
        Reserved,
        Lost
    }

    public enum Genre
    {
        Fiction,
        Science,
        History,
        Technology,
        Art,
        Other
    }

    public enum UserRole
    {
        Admin,
        Librarian,
        Reader
    }
}