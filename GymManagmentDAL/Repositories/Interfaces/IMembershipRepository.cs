using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    internal interface IMembershipRepository
    {
        int Add(Membership membership);
        int Update(Membership membership);
        int Delete(int id);
        Membership GetMembershipById(int id);
        IEnumerable<Membership> GetAllMemberships();
    }
}
