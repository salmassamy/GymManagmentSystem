using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    internal class HealthRecordRepository : IHealthRecordRepository
    {
     
        private readonly GymDBContext _dbContext;

        // اطلب الـ Context هنا بدلاً من عمل new
        public HealthRecordRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Add(HealthRecord record)
        {
            _dbContext.HealthRecords.Add(record);
            return _dbContext.SaveChanges();
        }

        public int Update(HealthRecord record)
        {
            _dbContext.HealthRecords.Update(record);
            return _dbContext.SaveChanges();
        }

        public int Delete(int id)
        {
            var record = _dbContext.HealthRecords.Find(id);
            if (record is null) return 0;

            _dbContext.HealthRecords.Remove(record);
            return _dbContext.SaveChanges();
        }

        public HealthRecord GetHealthRecordById(int id) =>
            _dbContext.HealthRecords.Find(id)!;

        public IEnumerable<HealthRecord> GetAllHealthRecords() =>
            _dbContext.HealthRecords.ToList();
    }
}