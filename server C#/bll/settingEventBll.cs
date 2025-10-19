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
    public class settingEventBll:IsettingEventBll
    {
        IsettingEventDal idal;
        IMapper iMapper;
        public settingEventBll(IsettingEventDal idal)
        {
            this.idal = idal;
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<myProfile>();
            });
            iMapper = config.CreateMapper();
        }

        public List<settingEventDto> getAll()
        {
            List<SettingEvent> l = idal.getAll();
            return iMapper.Map<List<SettingEvent>, List<settingEventDto>>(l);
        }

        public bool add(settingEventDto c)
        {

            return idal.add(iMapper.Map<settingEventDto, SettingEvent>(c));
        }

        public List<settingEventDto> getById(int id)
        {
            List<SettingEvent> l=idal.getById(id);
            return iMapper.Map<List<SettingEvent>, List<settingEventDto>>(l);
        }

        public List<settingEventDto> getByManagerId(int id)
        {
            List<SettingEvent> l = idal.getByManagerId(id);
            return iMapper.Map<List<SettingEvent>, List<settingEventDto>>(l);
        }

        public List<settingEventDto> getByUserId(int id)
        {
            List<SettingEvent> l = idal.getByUserId(id);
            return iMapper.Map<List<SettingEvent>, List<settingEventDto>>(l);
        }

        public bool update(int id, string status)
        {
            return idal.update(id, status);
        }

        public settingEventDto? HaveSettingEvent(int userId)
        {
            SettingEvent? settingEvent = idal.HaveSettingEvent(userId);
            if (settingEvent == null)
                return null;

            return iMapper.Map<SettingEvent, settingEventDto>(settingEvent);

        }

        public bool remove(int eventId)
        {
            return idal.remove(eventId);  
        }
    }
}
