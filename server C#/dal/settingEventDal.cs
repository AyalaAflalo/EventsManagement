using dal.modules;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public class settingEventDal : IsettingEventDal
    {
        public List<SettingEvent> getAll()
        {
            using (var db = new EventsManagementContext())
            {
                return db.SettingEvents.Include(x=> x.User).Include(x => x.Business).ToList();
            }
        }
        public bool add(SettingEvent c)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {

                    db.SettingEvents.Add(c);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<SettingEvent> getById(int id)
        {
            List<SettingEvent> l = new List<SettingEvent>();
            using (var db =new EventsManagementContext())
            {  
                foreach(var item in db.SettingEvents.Include(x => x.User).Include(x => x.Business))
                {
                    if(item.BusinessId==id)
                        l.Add(item);
                }
            }
            return l;
        }

        public List<SettingEvent> getByManagerId(int id)
        {
            List<SettingEvent> l = new List<SettingEvent>();
            List<BusinessOwner> businesses = new List<BusinessOwner>();
            using (var db = new EventsManagementContext())
            {   
                foreach(var b in db.BusinessOwners) 
                {
                  businesses.Add(b);
                }
                foreach (var item in db.SettingEvents.Include(x => x.User).Include(x => x.Business))
                {
                    foreach( var b in businesses)
                    {
                        if(item.BusinessId == b.BusinessId && b.ManagerId == id)
                            l.Add(item) ;
                    }
                }
            }
            return l;
        }

        public List<SettingEvent> getByUserId(int id)
        {
            List<SettingEvent> l = new List<SettingEvent>();
            using (var db = new EventsManagementContext())
            {
                foreach (var item in db.SettingEvents.Include(x => x.User).Include(x => x.Business))
                {
                    if (item.UserId == id)
                        l.Add(item);
                }
            }
            return l;
        }

        public bool update(int id, string status)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {
                    SettingEvent? settingEvent = db.SettingEvents.FirstOrDefault(x => x.SettingId == id);
                    if (settingEvent == null)
                        return false;
                    settingEvent.SettingStatus = status;
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public SettingEvent? HaveSettingEvent(int userId)
        {
            using (var db = new EventsManagementContext())
            {
                return db.SettingEvents.Where(x => x.UserId == userId && x.SettingDate > DateTime.Now).Include(x => x.Business).Include(x => x.User).FirstOrDefault();
            }
        }

        public bool remove(int eventId)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {
                    SettingEvent? settingEvent = db.SettingEvents.Where(x => x.SettingId == eventId).FirstOrDefault();
                    if(settingEvent == null) return false;
                    db.SettingEvents.Remove(settingEvent);
                    db.SaveChanges();
                }
                return true;
            }
            catch(Exception e) 
            {
                return false;
            }
        }
    }
}
