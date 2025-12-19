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
    internal class SessionRepository : GenericRepository<Session>
    {
        private readonly GymDBContext _dBContext;

        public SessionRepository(GymDBContext dBContext) : base(dBContext)
        {
        }
    } 

   

    //    public int Add(Session session)
    //    {
    //        _dBContext.Sessions.Add(session);
    //        return _dBContext.SaveChanges();
    //    }

    //    public int Delete(Session session)
    //    {
    //        _dBContext.Sessions.Remove(session);
    //        return _dBContext.SaveChanges();
    //    }

    //    public IEnumerable<Session> GetAllSessions()=>
    //        _dBContext.Sessions
    //        .ToList();
    //    public Session GetById(int id)=>
    //        _dBContext.Sessions.Find(id)!;

    //    public int Update(Session session)
    //    {
    //        _dBContext.Sessions.Update(session);
    //        return _dBContext.SaveChanges();
    //    }
    //}
}