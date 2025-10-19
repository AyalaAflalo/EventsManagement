using System;
using System.Collections.Generic;

namespace dal.modules;

public partial class User
{
    public int UserId { get; set; }

    public string UserFirstName { get; set; } = null!;

    public string UserLastName { get; set; } = null!;

    public string UserMail { get; set; } = null!;

    public string? UserPhone { get; set; }

    public virtual ICollection<BusinessOwner> BusinessOwners { get; } = new List<BusinessOwner>();

    public virtual ICollection<SettingEvent> SettingEvents { get; } = new List<SettingEvent>();
}
