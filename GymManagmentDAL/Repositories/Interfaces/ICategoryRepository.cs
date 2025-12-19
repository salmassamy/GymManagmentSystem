using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    internal interface ICategoryRepository
    {
        int Add(Category category);
        int Update(Category category);
        int Delete(int id);
        Category GetCategoryById(int id);
        IEnumerable<Category> GetAllCategories();
    }
}
