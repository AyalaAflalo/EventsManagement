using System;
using System.Collections.Generic;

namespace dal.modules;

public partial class TypeEvent
{
    public int EventId { get; set; }

    public string EventName { get; set; } = null!;

    public virtual ICollection<Association> Associations { get; } = new List<Association>();
}
