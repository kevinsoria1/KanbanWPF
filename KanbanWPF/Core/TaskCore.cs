using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace KanbanWPF
{
    public enum TaskStatus { Pendiente, EnProceso, Completado, Bloqueado }
    public enum TaskPriority { Baja, Media, Alta }

    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class TaskModel : ObservableObject
    {
        private string _title;
        private string _description;
        private TaskStatus _status;
        private TaskPriority _priority;
        private DateTime _dueDate;

        public Guid Id { get; set; } = Guid.NewGuid();

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public TaskStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public TaskPriority Priority
        {
            get => _priority;
            set { _priority = value; OnPropertyChanged(); }
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set { _dueDate = value; OnPropertyChanged(); OnPropertyChanged(nameof(DateDisplay)); }
        }

        public string DateDisplay => DueDate.ToShortDateString();
    }

    public class BoardData
    {
        public List<TaskModel> Pending { get; set; }
        public List<TaskModel> InProgress { get; set; }
        public List<TaskModel> Completed { get; set; }
        public List<TaskModel> Blocked { get; set; }
    }

    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<TaskModel> PendingTasks { get; set; }
        public ObservableCollection<TaskModel> InProgressTasks { get; set; }
        public ObservableCollection<TaskModel> CompletedTasks { get; set; }
        public ObservableCollection<TaskModel> BlockedTasks { get; set; }

        private string _filePath = "tasks.json";

        public MainViewModel()
        {
            LoadData();
        }

        public void AddTask(string title, TaskStatus status)
        {
            var newTask = new TaskModel
            {
                Title = title,
                Description = "Doble clic para editar...",
                Status = status,
                Priority = TaskPriority.Media,
                DueDate = DateTime.Now.AddDays(7)
            };
            GetListByStatus(status).Add(newTask);
            SaveData();
        }

        public void DeleteTask(TaskModel task)
        {
            if (task == null) return;
            GetListByStatus(task.Status).Remove(task);
            SaveData();
        }

        public void MoveTask(TaskModel task, TaskStatus newStatus)
        {
            GetListByStatus(task.Status).Remove(task);
            task.Status = newStatus;
            GetListByStatus(newStatus).Add(task);
            SaveData();
        }

        public ObservableCollection<TaskModel> GetListByStatus(TaskStatus status)
        {
            switch (status)
            {
                case TaskStatus.Pendiente: return PendingTasks;
                case TaskStatus.EnProceso: return InProgressTasks;
                case TaskStatus.Completado: return CompletedTasks;
                case TaskStatus.Bloqueado: return BlockedTasks;
                default: return PendingTasks;
            }
        }

        public void SaveData()
        {
            try
            {
                var data = new BoardData
                {
                    Pending = new List<TaskModel>(PendingTasks),
                    InProgress = new List<TaskModel>(InProgressTasks),
                    Completed = new List<TaskModel>(CompletedTasks),
                    Blocked = new List<TaskModel>(BlockedTasks)
                };
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }

        private void LoadData()
        {
            PendingTasks = new ObservableCollection<TaskModel>();
            InProgressTasks = new ObservableCollection<TaskModel>();
            CompletedTasks = new ObservableCollection<TaskModel>();
            BlockedTasks = new ObservableCollection<TaskModel>();

            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath);
                    var data = JsonSerializer.Deserialize<BoardData>(json);
                    if (data != null)
                    {
                        if (data.Pending != null) PendingTasks = new ObservableCollection<TaskModel>(data.Pending);
                        if (data.InProgress != null) InProgressTasks = new ObservableCollection<TaskModel>(data.InProgress);
                        if (data.Completed != null) CompletedTasks = new ObservableCollection<TaskModel>(data.Completed);
                        if (data.Blocked != null) BlockedTasks = new ObservableCollection<TaskModel>(data.Blocked);
                    }
                }
                catch { }
            }
        }
    }
}