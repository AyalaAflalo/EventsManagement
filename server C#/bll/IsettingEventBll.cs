using dal.modules;
using dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bll
{
    public interface IsettingEventBll
    {
        public List<settingEventDto> getAll();
        public bool add(settingEventDto c);
        public bool update(int id, string status);
        public bool remove(int evenId);
        public settingEventDto? HaveSettingEvent(int userId);
        public List<settingEventDto> getByManagerId(int id);
        public List<settingEventDto> getByUserId(int id);
        public List<settingEventDto> getById(int id);
    }
}
