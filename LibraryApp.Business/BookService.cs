using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class BookService
    {
        private IBaseRepository<Book> repo = new BookRepository();

        public List<Book> GetAll() => repo.GetAll();
        public Book GetById(int id) => repo.GetById(id);
        public void Add(Book book) => repo.Add(book);
        public void Update(Book book) => repo.Update(book);
        public void Delete(int id) => repo.Delete(id);
    }
}