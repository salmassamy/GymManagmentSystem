using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Enities;
using GymManagmentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDBContext _dBContext;

        public GenericRepository(GymDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public int Add(TEntity entity)
        {
          _dBContext.Set<TEntity>().Add(entity);
            return _dBContext.SaveChanges();
        }

        public int Delete(TEntity entity)
        {
            _dBContext.Set<TEntity>().Remove(entity);
            return _dBContext.SaveChanges();
        }


        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>?condition = null)
        {
            if(condition is null)
                return _dBContext.Set<TEntity>().AsNoTracking().ToList();
            else
                return _dBContext.Set<TEntity>().AsNoTracking().Where(condition).ToList(); 

        }

        public TEntity GetById(int id)=>
            _dBContext.Set<TEntity>().Find(id)!;
        public int Update(TEntity entity)
        {
            _dBContext.Set<TEntity>().Update(entity);
            return _dBContext.SaveChanges();
        }
    }
}
