using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public class usersDal:IusersDal
    {
        public List<User> getAll()
        {
            using (var db = new EventsManagementContext())
            {
                return db.Users.ToList();
            }
        }
       
        public User add(User c)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {

                    db.Users.Add(c);
                    db.SaveChanges();
                }
                return c;
            }
            catch (Exception ex)
            {
                return null;
            }

        }
    }
}
