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
    public class PlaneRepository : IPlanRepository
    {
        private readonly GymDBContext _dbContext;
        public PlaneRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }


        public int Update(Plane plane)
        {
            _dbContext.Planes.Update(plane);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var plane = _dbContext.Planes.Find(id);
            if (plane is null) return 0;

            _dbContext.Planes.Remove(plane);
            return _dbContext.SaveChanges();
        }

        public Plane GetPlaneById(int id) => 
            _dbContext.Planes.Find(id)!;

        public IEnumerable<Plane> GetAllPlanes() =>
            _dbContext.Planes.ToList();
    }
}