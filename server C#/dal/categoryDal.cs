using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public class categoryDal : IcategoryDal
    {
        public List<Category> getAll()
        {
            using (var db = new EventsManagementContext())
            {
                return db.Categories.ToList();
            }
        }
        public bool add(Category c)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {

                    db.Categories.Add(c);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public Category getById(int? id)
        {
            Category c;
            using (var db = new EventsManagementContext())
            {
                c = db.Categories.FirstOrDefault(categoryDal => categoryDal.CategoryId == id);
            }
            return c;
        }
    }
}
