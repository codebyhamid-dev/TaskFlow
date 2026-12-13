using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public int AssignedToId { get; set; }   // Foreign key to the User entity (assuming you have a User entity)

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public ICollection<Comment> Comments { get; set; } = [];
}
