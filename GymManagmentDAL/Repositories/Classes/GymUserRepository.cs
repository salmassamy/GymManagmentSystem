using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    internal class GymUserRepository :GenericRepository<GymUser>
    {
        private readonly GymDBContext _dbContext;

        public GymUserRepository(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        //public int Add(GymUser user)
        //{
        //    _dbContext.Add(user); // EF هيفهم لوحده هو Member ولا Trainer
        //    return _dbContext.SaveChanges();
        //}

        //public int Update(GymUser user)
        //{
        //    _dbContext.Update(user);
        //    return _dbContext.SaveChanges();
        //}

        //public int Delete(int id)
        //{
        //    // هنا بنبحث في الـ Users بشكل عام
        //    var user = _dbContext.Find<GymUser>(id);
        //    if (user is null) return 0;

        //    _dbContext.Remove(user);
        //    return _dbContext.SaveChanges();
        //}

        //public GymUser GetUserById(int id) =>
        //    _dbContext.Find<GymUser>(id)!;

        //public IEnumerable<GymUser> GetAllUsers() =>
        //    _dbContext.Set<GymUser>().ToList();
    }
}