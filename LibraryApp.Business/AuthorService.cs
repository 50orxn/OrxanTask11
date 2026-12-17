using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class AuthorService
    {
        private IBaseRepository<Author> repo = new AuthorRepository();

        public List<Author> GetAll() => repo.GetAll();
        public Author GetById(int id) => repo.GetById(id);
        public void Add(Author author) => repo.Add(author);
        public void Update(Author author) => repo.Update(author);
        public void Delete(int id) => repo.Delete(id);
    }
}