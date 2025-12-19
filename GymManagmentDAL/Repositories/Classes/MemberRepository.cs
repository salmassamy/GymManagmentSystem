using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    internal class MemberRepository : GenericRepository<Member>
    {
        private readonly GymDBContext _dbContext;

        //ask clr inject object from GymDBContext
        public MemberRepository(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        //public int Add(Member member)
        //{
        //    _dbContext.Members.Add(member); 
        //    return _dbContext.SaveChanges();
        //}
         

        //public int Delete(Member entity)
        //{
        //    _dbContext.Members.Remove(entity);
        //    return _dbContext.SaveChanges();
        //}

        //public IEnumerable<Member> GetAll()=>
        //    _dbContext.Members.ToList();

        //public Member GetById(int id)=>
        //    _dbContext.Members.Find(id)!;

      

        //public int Update(Member member)
        //{
        //    _dbContext.Members.Update(member);
        //    return _dbContext.SaveChanges();

        //}
    }
}
