using System;
using System.Collections.Generic;

namespace dal.modules;

public partial class Association
{
    public int AssociationId { get; set; }

    public int BusinessId { get; set; }

    public int EventId { get; set; }

    public virtual BusinessOwner Business { get; set; } = null!;

    public virtual TypeEvent Event { get; set; } = null!;
}
