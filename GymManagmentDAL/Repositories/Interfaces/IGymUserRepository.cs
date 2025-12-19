using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    internal interface IGymUserRepository
    {
        int Add(GymUser user);
        int Update(GymUser user);
        int Delete(int id);
        GymUser GetUserById(int id);
        IEnumerable<GymUser> GetAllUsers();
    }
}
