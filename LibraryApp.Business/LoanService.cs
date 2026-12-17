using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private IBaseRepository<Loan> repo = new LoanRepository();

        public List<Loan> GetAll() => repo.GetAll();
        public Loan GetById(int id) => repo.GetById(id);
        public void Add(Loan loan) => repo.Add(loan);
        public void Update(Loan loan) => repo.Update(loan);
        public void Delete(int id) => repo.Delete(id);
    }
}