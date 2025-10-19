using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public interface IassociationDal
    {
        public List<Association> getAll();
        public bool add(Association c);
    }
}
