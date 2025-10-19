using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public interface IusersDal
    {
        public List<User> getAll();
        public User add(User c);
       // public bool remove(int id);
    }
}
