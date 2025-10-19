using AutoMapper;
using dal.modules;
using dal;
using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public class usersBll:IusersBll
    {
        IusersDal idal;
        IMapper iMapper;
        public usersBll(IusersDal idal)
        {
            this.idal = idal;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myProfile>();
            });
            iMapper = config.CreateMapper();
        }

        public List<usersDto> getAll()
        {
            List<User> l = idal.getAll();
            return iMapper.Map<List<User>, List<usersDto>>(l);
        }

        public usersDto add(usersDto c)
        {
           
            return iMapper.Map < User, usersDto > (idal.add(iMapper.Map<usersDto, User>(c)));
        }
        //  מקבלת שם משתמש וסיסמה ובודקת אם הוא קיים או לא
        public usersDto ifUser(string nameUser, string email)
        {
            if (nameUser == null || email == null) return null;
            //שליפת כל המשתמשים
            List<User> lu = idal.getAll();
            User t = lu.FirstOrDefault(k => k.UserFirstName == nameUser && k.UserMail == email);
            if (t == null) return null;
            return iMapper.Map<User, usersDto>(t);
        }
        //public usersDto displayBusinessOwner(int manager) { 

        //} 


    }
}
