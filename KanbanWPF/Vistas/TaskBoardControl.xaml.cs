using System.Windows;
using System.Windows.Controls;
// Referencia a tus modelos
using KanbanWPF;

namespace KanbanWPF.Vistas
{
    public partial class TaskBoardControl : UserControl
    {
        public TaskBoardControl()
        {
            InitializeComponent();
        }

        // Lógica para añadir tarea rápida
        private void BtnAddPending_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is MainViewModel vm)
            {
                string titulo = Microsoft.VisualBasic.Interaction.InputBox("Título de la tarea:", "Nueva Tarea", "Nueva Tarea");
                if (!string.IsNullOrWhiteSpace(titulo))
                {
                    vm.AddTask(titulo, TaskStatus.Pendiente);
                }
            }
        }

        // --- Lógica del Drag & Drop (Soltar) ---
        private void HandleDrop(DragEventArgs e, TaskStatus newStatus)
        {
            if (e.Data.GetDataPresent(typeof(TaskModel)))
            {
                var task = e.Data.GetData(typeof(TaskModel)) as TaskModel;
                if (task != null && this.DataContext is MainViewModel vm)
                {
                    vm.MoveTask(task, newStatus);
                }
            }
        }

        private void Pending_Drop(object sender, DragEventArgs e) => HandleDrop(e, TaskStatus.Pendiente);
        private void InProgress_Drop(object sender, DragEventArgs e) => HandleDrop(e, TaskStatus.EnProceso);
        private void Completed_Drop(object sender, DragEventArgs e) => HandleDrop(e, TaskStatus.Completado);
        private void Blocked_Drop(object sender, DragEventArgs e) => HandleDrop(e, TaskStatus.Bloqueado);
    }
}