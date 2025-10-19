using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public interface IcategoryDal
    {
        public List<Category> getAll();
        public bool add(Category c);
        public Category getById(int? id);

    }
}
