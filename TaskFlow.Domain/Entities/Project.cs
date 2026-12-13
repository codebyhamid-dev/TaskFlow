using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;
public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int OwnerId { get; set; } // Foreign key to the User entity (assuming you have a User entity)

    public ICollection<TaskItem> Tasks { get; set; } = [];
}