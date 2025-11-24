using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoLibrary
{
    public class TaskItem
    {
        private int taskId;
        private string title;
        private string description;
        private DateTime dueDate;
        private bool isCompleted;

        // Properties for encapsulation
        public int TaskId
        {
            get { return taskId; }
            set { taskId = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public DateTime DueDate
        {
            get { return dueDate; }
            set { dueDate = value; }
        }

        public bool IsCompleted
        {
            get { return isCompleted; }
            set { isCompleted = value; }
        }

        // Optional: Constructor
        public TaskItem() { }
        public TaskItem(int id, string title, string desc, DateTime due)
        {
            TaskId = id;
            Title = title;
            Description = desc;
            DueDate = due;
            IsCompleted = false;
        }
    }
}
