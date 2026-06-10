using LibraryApp.Data;
using LibraryApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApp.Controllers
{
    public class BookController
    {
        private readonly LibraryContext context;

        public BookController(LibraryContext context)
        {
            this.context = context;
        }

        public List<BorrowedBook> GetAll() => context.BorrowedBooks.ToList();

        public BorrowedBook GetById(int id) => context.BorrowedBooks.Find(id);

        public void Add(BorrowedBook book)
        {
            context.BorrowedBooks.Add(book);
            context.SaveChanges();
        }

        public void Update(BorrowedBook newBook)
        {
            var currentBook = context.BorrowedBooks.Find(newBook.BookId);
            if (currentBook != null)
            {
                context.Entry(currentBook).CurrentValues.SetValues(newBook);
                context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var book = context.BorrowedBooks.Find(id);
            if (book != null)
            {
                context.BorrowedBooks.Remove(book);
                context.SaveChanges();
            }
        }
    }
}
