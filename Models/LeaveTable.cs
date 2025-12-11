using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Models;

[Table("LeaveTable")]
public partial class LeaveTable
{
    [Key]
    [Column("leaveID")]
    public int LeaveId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string? Remarks { get; set; }

    [InverseProperty("Leave")]
    public virtual ICollection<LeaveTypewiseLeave> LeaveTypewiseLeaves { get; set; } = new List<LeaveTypewiseLeave>();
}
