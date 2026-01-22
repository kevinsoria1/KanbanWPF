using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using KanbanWPF;

namespace KanbanWPF.Vistas // <--- Namespace corregido
{
    public partial class TaskItemControl : UserControl
    {
        public TaskItemControl()
        {
            InitializeComponent();
        }

        // Evento para iniciar el Arrastrar (Drag)
        private void UserControl_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && this.DataContext != null)
            {
                var task = this.DataContext as TaskModel;
                DragDrop.DoDragDrop(this, task, DragDropEffects.Move);
            }
        }

        // Borrar Tarea
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var task = this.DataContext as TaskModel;
            // Buscamos el ViewModel principal a través de la ventana
            if (Application.Current.MainWindow.DataContext is MainViewModel vm)
            {
                vm.DeleteTask(task);
            }
        }

        // Editar (Simulado)
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var task = this.DataContext as TaskModel;
            string nuevoTitulo = Microsoft.VisualBasic.Interaction.InputBox("Editar Título:", "Editar Tarea", task.Title);
            if (!string.IsNullOrEmpty(nuevoTitulo))
            {
                task.Title = nuevoTitulo;
                // Forzamos guardado (simple)
                if (Application.Current.MainWindow.DataContext is MainViewModel vm) vm.SaveData();
            }
        }

        // Cambiar Prioridad al hacer clic (Baja -> Media -> Alta)
        private void Priority_Click(object sender, MouseButtonEventArgs e)
        {
            var task = this.DataContext as TaskModel;
            if (task.Priority == TaskPriority.Alta) task.Priority = TaskPriority.Baja;
            else task.Priority++;

            if (Application.Current.MainWindow.DataContext is MainViewModel vm) vm.SaveData();
        }

        // Cambiar Fecha (Añade 1 día por ejemplo)
        private void Date_Click(object sender, MouseButtonEventArgs e)
        {
            var task = this.DataContext as TaskModel;
            task.DueDate = task.DueDate.AddDays(1);
            if (Application.Current.MainWindow.DataContext is MainViewModel vm) vm.SaveData();
        }
    }
}