using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public interface Itype_eventDal
    {
        public List<TypeEvent> getAll();
        public bool add(TypeEvent c);
        public bool remove(int id);  
    }
}
