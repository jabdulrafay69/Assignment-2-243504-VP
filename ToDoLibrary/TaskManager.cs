using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoLibrary
{
    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();

        // Add Task
        public void AddTask(TaskItem task)
        {
            tasks.Add(task);
        }

        // Update Task
        public bool UpdateTask(int id, TaskItem updatedTask)
        {
            var task = tasks.FirstOrDefault(t => t.TaskId == id);
            if (task != null)
            {
                task.Title = updatedTask.Title;
                task.Description = updatedTask.Description;
                task.DueDate = updatedTask.DueDate;
                return true;
            }
            return false;
        }

        // Delete Task
        public bool DeleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.TaskId == id);
            if (task != null)
            {
                tasks.Remove(task);
                return true;
            }
            return false;
        }

        // Get all tasks
        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }

        // Mark as Completed
        public bool MarkAsCompleted(int id)
        {
            var task = tasks.FirstOrDefault(t => t.TaskId == id);
            if (task != null)
            {
                task.IsCompleted = true;
                return true;
            }
            return false;
        }
    }
}

