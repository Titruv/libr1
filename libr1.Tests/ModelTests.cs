using Microsoft.VisualStudio.TestTools.UnitTesting;
using libr1.Models;

namespace libr1.Tests
{
    [TestClass]
    public class ModelTests
    {
        [TestMethod]
        public void Book_Clone_CreatesIndependentCopy()
        {
            
            var original = new Book
            {
                Id = 1,
                Title = "Test Book",
                Author = "Test Author",
                TotalCopies = 5,
                AvailableCopies = 3
            };

            
            var cloned = (Book)original.Clone();
            cloned.Title = "Changed Title";
            cloned.AvailableCopies = 10;

            
            Assert.AreEqual("Test Book", original.Title);
            Assert.AreEqual(3, original.AvailableCopies);
            Assert.AreEqual("Changed Title", cloned.Title);
            Assert.AreEqual(10, cloned.AvailableCopies);
        }

        [TestMethod]
        public void Book_IsAvailable_ReturnsCorrectValue()
        {
            var book = new Book { AvailableCopies = 0 };
            Assert.IsFalse(book.IsAvailable);

            book.AvailableCopies = 1;
            Assert.IsTrue(book.IsAvailable);
        }

        [TestMethod]
        public void Reader_FullName_ReturnsCorrectFormat()
        {
            var reader = new Reader
            {
                LastName = "Иванов",
                FirstName = "Иван",
                MiddleName = "Петрович"
            };

            var fullName = reader.FullName;
            Assert.AreEqual("Иванов Иван Петрович", fullName);
        }

        [TestMethod]
        public void Reader_Age_CalculatesCorrectly()
        {
            var reader = new Reader { Birthday = new DateTime(2000, 1, 1) };
            var expectedAge = DateTime.Today.Year - 2000;
            if (DateTime.Today < new DateTime(DateTime.Today.Year, 1, 1))
                expectedAge--;

            var age = reader.Age;
            Assert.AreEqual(expectedAge, age);
        }

        [TestMethod]
        public void Loan_IsOverdue_ReturnsCorrectValue()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-1),
                IsReturned = false
            };

            Assert.IsTrue(loan.IsOverdue);

            loan.IsReturned = true;
            Assert.IsFalse(loan.IsOverdue);
        }

        [TestMethod]
        public void Loan_DaysOverdue_CalculatesCorrectly()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-5),
                IsReturned = false
            };

            var daysOverdue = loan.DaysOverdue;
            Assert.AreEqual(5, daysOverdue);
        }

        [TestMethod]
        public void Loan_CalculateFine_ReturnsCorrectAmount()
        {
            var loan = new Loan
            {
                DueDate = DateTime.Today.AddDays(-3),
                IsReturned = false
            };

            var fine = loan.CalculateFine(50);
            Assert.AreEqual(150, fine);
        }
    }
}