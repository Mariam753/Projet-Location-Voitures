using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.Domain.Enums
{
    public enum RentalStatus
    {
        Pending = 0,
        Confirmed = 1,
        Active = 2,
        Completed = 3,
        Cancelled = 4
    }
}
