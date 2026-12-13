using System;
using System.Collections.Generic;
using System.Text;
using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;
public class Comment : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public int UserId { get; set; } // Foreign key to the User entity (assuming you have a User entity)

    public int TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;
}
