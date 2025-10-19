using dal.modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dal
{
    public interface IsettingEventDal
    {
        public List<SettingEvent> getAll();
        public bool add(SettingEvent c);
        public bool remove(int eventId);
        public bool update(int id, string status);
        public List<SettingEvent> getByManagerId(int id);
        public List<SettingEvent> getByUserId(int id);
        public List<SettingEvent> getById(int id);
        public SettingEvent? HaveSettingEvent(int userId);
    }
}
