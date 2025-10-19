using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public class associationDal:IassociationDal
    {

        public List<Association> getAll()
        {
            using (var db = new EventsManagementContext())
            {
                return db.Associations.ToList();
            }
        }
        public bool add(Association c)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {

                    db.Associations.Add(c);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
    }
}
