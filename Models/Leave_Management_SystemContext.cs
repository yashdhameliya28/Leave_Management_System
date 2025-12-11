using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Models;

public partial class Leave_Management_SystemContext : DbContext
{
    public Leave_Management_SystemContext()
    {
    }

    public Leave_Management_SystemContext(DbContextOptions<Leave_Management_SystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LeaveTable> LeaveTable { get; set; }

    public virtual DbSet<LeaveTypewiseLeave> LeaveTypewiseLeave { get; set; }

}