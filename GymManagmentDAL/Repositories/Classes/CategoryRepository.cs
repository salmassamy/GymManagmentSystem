using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    internal class CategoryRepository :GenericRepository<Category>
    {
        private readonly GymDBContext _dbContext;
        public CategoryRepository(GymDBContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    //    public int Add(Category category)
    //    {
    //        _dbContext.Categories.Add(category);
    //        return _dbContext.SaveChanges();
    //    }

    //    public int Update(Category category)
    //    {
    //        _dbContext.Categories.Update(category);
    //        return _dbContext.SaveChanges();
    //    }

    //    public int Delete(int id)
    //    {
    //        var category = _dbContext.Categories.Find(id);
    //        if (category is null) return 0;

    //        _dbContext.Categories.Remove(category);
    //        return _dbContext.SaveChanges();
    //    }

    //    public Category GetCategoryById(int id) =>
    //        _dbContext.Categories.Find(id)!;

    //    public IEnumerable<Category> GetAllCategories() =>
    //        _dbContext.Categories.ToList();
   }
}
