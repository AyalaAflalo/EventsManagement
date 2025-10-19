using AutoMapper;
using dal;
using dal.modules;
using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public class type_eventBll:Itype_eventBll
    {
        Itype_eventDal idal;
        IMapper iMapper;
        public type_eventBll(Itype_eventDal idal)
        {
            this.idal = idal;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myProfile>();
            });
            iMapper = config.CreateMapper();
        }

        public List<type_eventDto> getAll()
        {
            List<TypeEvent> l = idal.getAll();
            return iMapper.Map<List<TypeEvent>, List<type_eventDto>>(l);
        }

        public bool add(type_eventDto c)
        {

            return idal.add(iMapper.Map<type_eventDto, TypeEvent>(c));
        }

        public bool remove(int id)
        {
            try
            {
                using (var db = new EventsManagementContext())
                {
                    db.TypeEvents.Remove(db.TypeEvents.FirstOrDefault(o => o.EventId == id));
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
