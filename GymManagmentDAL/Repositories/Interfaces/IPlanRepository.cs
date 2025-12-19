using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        int Update(Plane plane);
        int Delete(int id);
        Plane GetPlaneById(int id);
        IEnumerable<Plane> GetAllPlanes();
    }
}
