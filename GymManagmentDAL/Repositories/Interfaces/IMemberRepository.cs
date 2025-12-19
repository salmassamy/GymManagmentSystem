using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    internal interface IMemberRepository :IGenericRepository<Member>
    {

        ////GETALL
        //IEnumerable<Member> GetAllMembers();
        ////getbyid
        //Member GetMemberById(int id);
        ////add
        //int Add(Member member);
        ////update
        //int Update(Member member);
        ////delete
        //int Delete(int id);
    }
}
