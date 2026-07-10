using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRDepartment.Domain.Entities;

public abstract class BaseEntity
{
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public string CreatedBy { get; set; } = "System";

    public DateTime? ModifiedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public bool IsActive { get; set; } = true;
}
