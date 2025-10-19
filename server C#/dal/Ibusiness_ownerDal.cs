using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public interface Ibusiness_ownerDal
    {
        public List<BusinessOwner> getAll();
        public BusinessOwner getById(int id);

        public bool add(BusinessOwner c);
        public int getByName(string name);
    }
}
