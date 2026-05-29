using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
namespace lab4
{
    [TestClass]
    public class BookTests
    {
        // ── Task 1: Polymorphism Tests ──────────────────────────────────────

        [TestMethod]
        public void TestPolymorphism_GetInfo_Method()
        {
            Book[] books = new Book[]
            {
                new Book("Generic Book", "John Smith"),
                new Magazine("Tech Weekly", "Jane Doe", 12),
                new Ebook("Learn C#", "Mark Jones", 5)
            };

            Assert.AreEqual("Generic Book by John Smith", books[0].GetInfo());
            Assert.AreEqual("Tech Weekly - Issue 12", books[1].GetInfo());
            Assert.AreEqual("Learn C# (Ebook, 5MB)", books[2].GetInfo());
        }

        [TestMethod]
        public void TestBook_GetInfo_ReturnsCorrectFormat()
        {
            Book b = new Book("Clean Code", "Robert Martin");
            Assert.AreEqual("Clean Code by Robert Martin", b.GetInfo());
        }

        [TestMethod]
        public void TestMagazine_GetInfo_ReturnsCorrectFormat()
        {
            Magazine m = new Magazine("National Geographic", "Editor", 99);
            Assert.AreEqual("National Geographic - Issue 99", m.GetInfo());
        }

        [TestMethod]
        public void TestEbook_GetInfo_ReturnsCorrectFormat()
        {
            Ebook e = new Ebook("The Pragmatic Programmer", "Hunt", 15);
            Assert.AreEqual("The Pragmatic Programmer (Ebook, 15MB)", e.GetInfo());
        }

        // ── Task 2: Error Handling Tests ────────────────────────────────────

        [TestMethod]
        public void TestBook_EmptyTitle_ThrowsArgumentException()
        {
            try
            {
                Book b = new Book("", "Some Author");
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void TestMagazine_NegativeIssueNumber_ThrowsArgumentException()
        {
            try
            {
                Magazine m = new Magazine("Some Magazine", "Some Author", -1);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void TestEbook_NegativeFileSize_ThrowsArgumentException()
        {
            try
            {
                Ebook e = new Ebook("Some Book", "Some Author", -5);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException) { }
        }

        // Task 3: Edge Cases

        [TestMethod]
        public void TestBook_NullTitle_ThrowsArgumentException()
        {
            try
            {
                Book b = new Book(null, "Some Author");
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void TestEbook_ZeroFileSize_ThrowsArgumentException()
        {
            try
            {
                Ebook e = new Ebook("Some Book", "Some Author", 0);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException) { }
        }

        [TestMethod]
        public void TestMagazine_ZeroIssueNumber_ThrowsArgumentException()
        {
            try
            {
                Magazine m = new Magazine("Some Magazine", "Some Author", 0);
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException) { }
        }
    }
}