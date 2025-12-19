using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    internal class TrainerRepository : GenericRepository<Trainer>
    {
        private readonly GymDBContext _dBContext;

        public TrainerRepository(GymDBContext dBContext) :base(dBContext)
        {
            //_dBContext = dBContext;
        }

        //public int Add(Trainer trainer)
        //{
        //   _dBContext.Trainers.Add(trainer);
        //    return _dBContext.SaveChanges();
        //}

        //public int Delete(Trainer trainer)
        //{
        //   _dBContext.Trainers.Remove(trainer);
        //    return _dBContext.SaveChanges();
        //}
        //public IEnumerable<Trainer> GetAll()=>
        //    _dBContext.Trainers.ToList();


        //public int Update(Trainer trainer)
        //{
        //    _dBContext.Trainers.Update(trainer);
        //    return _dBContext.SaveChanges();
        //}


        //public Trainer GetTrainerById(int id) =>
        //    _dBContext.Trainers.Find(id)!;

    }
}