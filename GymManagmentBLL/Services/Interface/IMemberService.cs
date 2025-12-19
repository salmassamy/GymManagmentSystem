using GymManagmentBLL.ViewModels.MemberViewModel;
using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Interface
{
    internal interface IMemberService 
    {
        IEnumerable<MemberViewModel> GetAllMember();
        bool CreateMember(CreateMemberViewModel createMember);
        MemberViewModel ? GetMemberDetails(int MemberId);
        HealthRecord ? GetMemberHealthRecord(int MemberId);


    }
}
