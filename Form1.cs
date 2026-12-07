using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskManager_Example
{
    public partial class Form1 : Form
    {

        //delegate bool TaskFilter(TaskItem task);

        //delegate void Notify(string message);
        //private Action<string> notify;
     
        private List<TaskItem> allTasks = new List<TaskItem>();

        public TaskManger manager = new TaskManger();

        public Form1()
        {
            InitializeComponent();

            comboBoxFilter.Items.AddRange(new string[]
            {
                "Все задачи",        // индекс 0
                "Выполненные",       // индекс 1
                "Невыполненные",      // индекс 2
                "Высокий приоритет",//3
                "невыполненные с приоритетом выше 3, отсортированные по дате создания"//4
            });
            comboBoxFilter.SelectedIndex = 0;

            //notify += LogTask;
            //notify += LogStatus;

            manager.TaskChanged += LogTask;
            manager.TaskChanged += LogStatus;
            manager.TaskChanged += UpdStats; 

        }

        private bool FilterAll(TaskItem t) => true;       // все
        private bool FilterDone(TaskItem t) => t.IsDone;  // выполненные
        private bool FilterNotDone(TaskItem t) => !t.IsDone; // невыполненные
        private bool FilterHighPriority(TaskItem t) => t.Priority >= 4;

        private bool Filter3PriorityNotDone(TaskItem t) => t.Priority >= 3 && !t.IsDone;


        //public void LogTask(TaskItem task,string action) => LB_Log.Items.Add($"[{DateTime.Now.ToString("HH:mm:ss")}] " + action +" " + task.ToString() + " Приоритет: " + task.Priority.ToString() );
        //public void LogStatus(TaskItem task, string action) => lbl_Status.Text = action + " " + task.ToString() + " Приоритет: " + task.Priority.ToString();
        public void LogTask(object sender, TaskEventArgs e) => LB_Log.Items.Add(
                    $"[{DateTime.Now.ToString("HH:mm:ss")}] " + e.action + ": " + e.task.Name + 
                    " Приоритет: " + e.task.Priority);
        public void LogStatus(object sender, TaskEventArgs e) => lbl_Status.Text = e.action + " " + e.task.Name + 
                    " Приоритет: " + e.task.Priority.ToString();
        private void UpdStats(object sender, TaskEventArgs e)
        {
            int c = allTasks.Count(t => t.IsDone);
            double avgPriority = 0;
            if (allTasks.Count() > 0)
            {
                 avgPriority = allTasks.Average(t => t.Priority);
            }
            double donePercent = allTasks.Count() > 0
            ? allTasks.Count(t => t.IsDone) * 100.0
            / allTasks.Count() : 0;

            int[] p = new int[5];

            for (int i = 0; i < 5; i++) {
                p[i] = allTasks.Count(t => t.Priority == i+1);
            }

            lbl_Stats.Text = $"Всего задач:{allTasks.Count()} Выполнено: {c} Осталось выолнить {allTasks.Count() - c}" +
                $"  Процент выполнения: {Math.Round(donePercent, 2)} Средний приоритет: {Math.Round(avgPriority, 2)}" +
                $"\n Количесво каждого приритета: 1 - {p[0]}  2 - {p[1]}  3 - {p[2]}  4 - {p[3]}  5 - {p[4]}  ";
        }

        private Func<TaskItem,bool> GetCurrentFilter()
        {
            switch (comboBoxFilter.SelectedIndex)
            {
                case 1: return FilterDone;
                case 2: return FilterNotDone;
                case 3: return FilterHighPriority;
                case 4: return Filter3PriorityNotDone;
                default: return FilterAll;
            }
        }

        private void ApplyFilter()
        {
            Func<TaskItem,bool> filter = GetCurrentFilter();
            listBoxTasks.Items.Clear();

            if (filter == Filter3PriorityNotDone)
            {
                allTasks = allTasks.OrderBy(t => t.CreatedAt).ThenByDescending(t => t.Priority).ToList();
            }
            else
            {
                allTasks = allTasks.OrderBy(t => t.IsDone).ThenByDescending(t => t.Priority).ToList();
            }
                for (int i = 0; i < allTasks.Count; i++)
                {
                    if (filter(allTasks[i]))
                    {
                        listBoxTasks.Items.Add(allTasks[i]);
                    }
                }
            //UpdStats();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название задачи!",
                    "Ошибка", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            TaskItem task = new TaskItem(
                textBoxName.Text,
                (int)numericPriority.Value);

            allTasks.Add(task);
            textBoxName.Clear();
            ApplyFilter();
            manager.Send(task, "Добавлена");
            //notify($"Добавлена задача: {task.Name} (приоритет {task.Priority})");

        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            TaskItem task = (TaskItem)listBoxTasks.SelectedItem;
            if (task == null) {
                MessageBox.Show("Выберите задачу",
                "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            allTasks.Remove(task);
            ApplyFilter();
            manager.Send(task, "Удалена");
            //notify($"Удалена задача: {task.Name} (приоритет {task.Priority})");
        }

        private void btn_Done_Click(object sender, EventArgs e)
        {
            TaskItem task = (TaskItem)listBoxTasks.SelectedItem;
            if (task == null)
            {
                MessageBox.Show("Выберите задачу",
                "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            
            task.ChangeIsDone();
            ApplyFilter();
            if (task.IsDone)
            {
                manager.Send(task, "Выполнена");
            }
            else
            {
                manager.Send(task, "Отмечена не выполненой");
            }
            //notify($"Выполнена задача: {task.Name} (приоритет {task.Priority})");
        }

        private void chbx_Notifycation_CheckedChanged(object sender, EventArgs e)
        {
            if (chbx_Notifycation.Checked)
            {
                manager.TaskChanged += LogTask;
                manager.TaskChanged += LogStatus;              
            }
            else
            {
                manager.TaskChanged -= LogTask;
                manager.TaskChanged -= LogStatus;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
    public class TaskItem
    {
        public string Name { get; set; }
        public int Priority { get; set; }
        public bool IsDone { get; set; }
        public DateTime CreatedAt { get; set; }

        public TaskItem(string name, int priority)
        {
            Name = name;
            Priority = priority;
            IsDone = false;
            CreatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            string status = IsDone ? "[V]" : "[ ]";
            return $"{status} [{Priority}] {Name}";
        }

        public void ChangeIsDone()
        {
            IsDone = !IsDone;
        }
    }

    public class TaskEventArgs : EventArgs
    {
        public TaskItem task { get; set; }
        public string action { get; set; }

        public TaskEventArgs(TaskItem task, string action)
        {
            this.task = task;
            this.action = action;
        }

    }
    public class TaskManger
    {
        public event EventHandler<TaskEventArgs> TaskChanged;

        public void Send(TaskItem task, string action)
        {
            TaskChanged?.Invoke(this, new TaskEventArgs(task,action));
        }
    }

}
