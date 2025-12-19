using GymManagmentDAL.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entities
{
    public class Trainer :GymUser
    {
       
        public Specialies Specialies { get; set; }
        #region treainer-session relation
        public ICollection<Session> TrainerSession { get; set; }=null!;
        #endregion
    }
}
