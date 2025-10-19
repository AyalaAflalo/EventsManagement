using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dto
{
    public class settingEventDto
    {
        public int SettingId { get; set; }

        public int BusinessId { get; set; }
        public string? BusinessName { get; set; }
        public int UserId { get; set; }
        public string? UserFirstName { get; set; }
        public string? UserLastName { get; set; }
        public string? UserMail { get; set; }

        public DateTime SettingDate { get; set; }

        public string SettingHour { get; set; } = null!;

        public string? SettingHourEnd { get; set; }

        public bool SettingAllDay { get; set; }

        public string SettingStatus { get; set; } = null!;
    }
}
