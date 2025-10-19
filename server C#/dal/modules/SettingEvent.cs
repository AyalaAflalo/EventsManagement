using System;
using System.Collections.Generic;

namespace dal.modules;

public partial class SettingEvent
{
    public int SettingId { get; set; }

    public int BusinessId { get; set; }

    public int UserId { get; set; }

    public DateTime SettingDate { get; set; }

    public string SettingHour { get; set; } = null!;

    public bool SettingAllDay { get; set; }

    public string SettingStatus { get; set; } = null!;

    public string? SettingHourEnd { get; set; }

    public virtual BusinessOwner Business { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
