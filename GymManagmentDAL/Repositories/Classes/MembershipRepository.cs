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
    internal class MembershipRepository :GenericRepository<Membership>
    {
        private readonly GymDBContext _dbContext;
        public MembershipRepository(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        //public int Add(Membership membership)
        //{
        //    _dbContext.Memberships.Add(membership);
        //    return _dbContext.SaveChanges();
        //}

        //public int Update(Membership membership)
        //{
        //    _dbContext.Memberships.Update(membership);
        //    return _dbContext.SaveChanges();
        //}

        public int Delete(int id)
        {
            var membership = _dbContext.Memberships.Find(id);
            if (membership is null) return 0;

            _dbContext.Memberships.Remove(membership);
            return _dbContext.SaveChanges();
        }

        public Membership GetMembershipById(int id) =>
            _dbContext.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .FirstOrDefault(m => m.Id == id)!;

        public IEnumerable<Membership> GetAllMemberships() =>
            _dbContext.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .ToList();
    }
}