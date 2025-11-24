using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoLibrary;

namespace ToDoApp
{
    public partial class Form1 : Form
    {
        TaskManager manager = new TaskManager();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void RefreshTaskList()
        {
            listBox1.Items.Clear();
            foreach (var task in manager.GetAllTasks())
            {
                string status = task.IsCompleted ? "[✔]" : "[ ]";
                listBox1.Items.Add($"{status} ID:{task.TaskId} | {task.Title} | {task.DueDate.ToShortDateString()}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TaskItem t = new TaskItem
            {
                TaskId = manager.GetAllTasks().Count + 1,
                Title = textBox1.Text,              // <-- changed
                Description = textBox2.Text,       // <-- changed
                DueDate = dateTimePicker1.Value,
                IsCompleted = false
            };
            manager.AddTask(t);
            RefreshTaskList();

            textBox1.Clear();
            textBox2.Clear();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                int id = listBox1.SelectedIndex + 1;
                TaskItem updated = new TaskItem
                {
                    TaskId = id,
                    Title = textBox1.Text,          // <-- changed
                    Description = textBox2.Text,    // <-- changed
                    DueDate = dateTimePicker1.Value,
                    IsCompleted = false
                };

                manager.UpdateTask(id, updated);
                RefreshTaskList();
            }
            else
            {
                MessageBox.Show("Select a task to update.");
            }
        }
    


        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                int id = listBox1.SelectedIndex + 1;
                manager.DeleteTask(id);
                RefreshTaskList();
            }
            else
            {
                MessageBox.Show("Please select a task to delete.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                int id = listBox1.SelectedIndex + 1;
                manager.MarkAsCompleted(id);
                RefreshTaskList();
            }
            else
            {
                MessageBox.Show("Please select a task to mark as completed.");
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count == 0)
            {
                MessageBox.Show("No tasks available.", "To-Do List");
                return;
            }

            // Combine all listbox items into one string with line breaks
            string allTasks = string.Join(Environment.NewLine, listBox1.Items.Cast<string>());

            // Show them in a message box
            MessageBox.Show(allTasks, "All Tasks");
        }
    }
}
