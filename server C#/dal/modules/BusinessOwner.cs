using System;
using System.Collections.Generic;

namespace dal.modules;

public partial class BusinessOwner
{
    public int BusinessId { get; set; }

    public string BusinessName { get; set; } = null!;

    public int ManagerId { get; set; }

    public string CityName { get; set; } = null!;

    public string StreetName { get; set; } = null!;

    public int NumHouse { get; set; }

    public string BusinessMail { get; set; } = null!;

    public string BusinessLogo { get; set; } = null!;

    public int? CategoryId { get; set; }

    public string? BusinessPhone { get; set; }

    public virtual ICollection<Association> Associations { get; } = new List<Association>();

    public virtual Category? Category { get; set; }

    public virtual User Manager { get; set; } = null!;

    public virtual ICollection<SettingEvent> SettingEvents { get; } = new List<SettingEvent>();
}
