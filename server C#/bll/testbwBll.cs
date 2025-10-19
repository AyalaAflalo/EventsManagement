using AutoMapper;
using dal;
using dal.modules;
using dto;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public class testbwBll : Ibusiness_ownerBll
    {
        Ibusiness_ownerDal idal;
        IMapper iMapper;
        IcategoryBll IcategoryBll;
        public testbwBll(Ibusiness_ownerDal idal, IcategoryBll IcategoryBll)
        {
            this.idal = idal;
            this.IcategoryBll = IcategoryBll;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myProfile>();
            });
            iMapper = config.CreateMapper();
        }
        public bool add(businessownerDto c)
        {
            return idal.add(iMapper.Map<businessownerDto, BusinessOwner>(c));
        }
        //שליפת בעלי ארועים שקשורים לקטוגריה מסוימת
        public List<businessownerDto> getbyidCategory(int id)
        {
            List<BusinessOwner> l = idal.getAll().Where(j => j.CategoryId == id).ToList();

            return iMapper.Map<List<BusinessOwner>, List<businessownerDto>>(l);
        }
        //  //מקבלת שם משתמש וסיסמה ובודקת אם הוא קיים או לא
        public Boolean ifBusinessowner(int idmanager)
        {

            List<BusinessOwner> l = idal.getAll();
            if (l.FirstOrDefault(i => i.ManagerId == idmanager) != null)
                return true;
            return false;
        }

        public List<categoryDto> getAllcategoryId(List<int> listidbusiness)
        {
            if(listidbusiness != null)
            {
                List<BusinessOwner> newlist = idal.getAll();
                List<businessownerDto> mylist = new List<businessownerDto>();
                foreach (var id in listidbusiness)
                {
                    BusinessOwner b = newlist.FirstOrDefault(i => i.ManagerId == id);
                    if(b != null)
                        mylist.Add(iMapper.Map<BusinessOwner, businessownerDto>(b));
                }
                List<categoryDto> returnlist = new List<categoryDto>();
                foreach (var bo in mylist)
                {
                    if (returnlist.Count != 0 && returnlist.FindIndex(b => b.CategoryName == bo.categoryname) == -1)
                    {
                        categoryDto c = IcategoryBll.getById(bo.CategoryId);
                        returnlist.Add(c);
                    }
                    else if (returnlist.Count == 0)
                    {
                        categoryDto c = IcategoryBll.getById(bo.CategoryId);
                        returnlist.Add(c);
                    }
                }
                return returnlist;
            }
            return null;
        }
        //מקבל קוד של עסק ומחזיר רשימה של בעלי העסקים
        public List<businessownerDto> getAllbusinessName(int idCategory)
        {
            List<BusinessOwner> b = idal.getAll().Where(l => l.CategoryId == idCategory).ToList();
            return iMapper.Map<List<BusinessOwner>, List<businessownerDto>>(b);
        }

        public List<businessownerDto> getAll()
        {
            List<BusinessOwner> list = idal.getAll();
            return iMapper.Map<List<BusinessOwner>, List<businessownerDto>>(list);
        }
        public int getByName(string name)
        {
            return idal.getByName(name);    
        }
        public businessownerDto getById(int id)
        {
            BusinessOwner b = idal.getById(id);
            return iMapper.Map<BusinessOwner, businessownerDto>(b);
        }
    }
}
