using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace dal
{
    public class testbw:Ibusiness_ownerDal

    {

        List<BusinessOwner> Ibusiness_ownerDal.getAll()
        {
            using (var db = new EventsManagementContext())
            {
                return db.BusinessOwners.Include(item => item.Category).ToList();
            }
        }
        public bool add(BusinessOwner c)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {

                    db.BusinessOwners.Add(c);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        public BusinessOwner getById(int id)
        {
            using (var db = new EventsManagementContext())
            {
                return db.BusinessOwners.FirstOrDefault(b=>b.BusinessId==id); ;
            }
        }


        public int getByName(string name)
        {
            using(var db=new EventsManagementContext())
            {
                return db.BusinessOwners.FirstOrDefault(b => b.BusinessName==name).BusinessId;
            }
        }
    }
}
