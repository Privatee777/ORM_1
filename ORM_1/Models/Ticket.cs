using System;
using System.Collections.Generic;

namespace ORM_1.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public string FlightType { get; set; } = null!;

    public decimal Price { get; set; }

    public bool IsSold { get; set; }

    public virtual Schedule Schedule { get; set; } = null!;
}
