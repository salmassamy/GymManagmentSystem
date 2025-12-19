using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entities
{
    public class Member : GymUser
    {
        public string phone;

        public String ? photo { get; set; }
        public HealthRecord? HealthRecord { get; set; } = null!;

        #region Member-Membership Relation

        public ICollection<Membership> MemberMemberships { get; set; } = null!;
        #endregion
        #region member-membersession
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;
        #endregion
    }
}
