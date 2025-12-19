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
    internal class MemberSessionRepository :GenericRepository<MemberSession>
    {
        private readonly GymDBContext _dbContext;
        public MemberSessionRepository(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        //public int Add(MemberSession memberSession)
        //{
        //    _dbContext.MemberSessions.Add(memberSession);
        //    return _dbContext.SaveChanges();
        //}

        //public int Update(MemberSession memberSession)
        //{
        //    _dbContext.MemberSessions.Update(memberSession);
        //    return _dbContext.SaveChanges();
        //}

        //public int Delete(int id)
        //{
        //    var memberSession = _dbContext.MemberSessions.Find(id);
        //    if (memberSession is null) return 0;

        //    _dbContext.MemberSessions.Remove(memberSession);
        //    return _dbContext.SaveChanges();
        //}

        public MemberSession GetMemberSessionById(int id) =>
            _dbContext.MemberSessions
                .Include(m => m.Member)   // عشان يجيب بيانات العضو مع الحصة
                .Include(m => m.Session)  // عشان يجيب بيانات الحصة نفسها
                .FirstOrDefault(m => m.Id == id)!;

        public IEnumerable<MemberSession> GetAllMemberSessions() =>
            _dbContext.MemberSessions
                .Include(m => m.Member)
                .Include(m => m.Session)
                .ToList();
    }
}