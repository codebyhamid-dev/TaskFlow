using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Domain.Enums
{
    public enum TaskItemStatus { Todo = 1, InProgress = 2, InReview = 3, Closed = 4 }

    public enum TaskPriority { Low = 1, Medium = 2, High = 3 }
}

