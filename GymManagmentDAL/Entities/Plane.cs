using GymManagmentDAL.Enities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entities
{
    public class Plane :BaseEntity
    {

        public string number { get; set; } = null!;
        public string discription { get; set; } = null!;
        public string durationDays { get; set; } = null!;
        public string Name { get; set; } = null!;
        public decimal price { get; set; }
        public bool IsActive { get; set; }
        #region plane-membership
        public ICollection<Membership> PlaneMember { get; set; } = null!;
        #endregion
    }
}
