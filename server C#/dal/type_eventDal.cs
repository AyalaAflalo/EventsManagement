using dal.modules;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public class type_eventDal : Itype_eventDal
    {
        public List<TypeEvent> getAll()
        {
            using (var db = new EventsManagementContext())
            {
                return db.TypeEvents.ToList();
            }
        }
        public bool add(TypeEvent c)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {

                    db.TypeEvents.Add(c);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        public bool remove(int id) 
        {
            try
            {
                using (var db = new EventsManagementContext())
                {
                    db.TypeEvents.Remove(db.TypeEvents.FirstOrDefault(o=>o.EventId==  id));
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