using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    internal interface IHealthRecordRepository
    {
        int Add(HealthRecord record);
        int Update(HealthRecord record);
        int Delete(int id);
        HealthRecord GetHealthRecordById(int id);
        IEnumerable<HealthRecord> GetAllHealthRecords();
    }
}
