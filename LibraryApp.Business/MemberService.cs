using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class MemberService
    {
        private IBaseRepository<Member> repo = new MemberRepository();

        public List<Member> GetAll() => repo.GetAll();
        public Member GetById(int id) => repo.GetById(id);
        public void Add(Member member) => repo.Add(member);
        public void Update(Member member) => repo.Update(member);
        public void Delete(int id) => repo.Delete(id);
    }
}