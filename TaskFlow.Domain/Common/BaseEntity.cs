using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Domain.Common;
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
}