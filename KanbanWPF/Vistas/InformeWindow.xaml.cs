using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using System.Drawing;
using KanbanWPF;

namespace KanbanWPF.Vistas
{
    public partial class InformeWindow : Window
    {
        private MainViewModel _viewModel;

        public InformeWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            if (_viewModel != null) CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                var todas = new List<TaskModel>();
                if (_viewModel.PendingTasks != null) todas.AddRange(_viewModel.PendingTasks);
                if (_viewModel.InProgressTasks != null) todas.AddRange(_viewModel.InProgressTasks);
                if (_viewModel.CompletedTasks != null) todas.AddRange(_viewModel.CompletedTasks);
                if (_viewModel.BlockedTasks != null) todas.AddRange(_viewModel.BlockedTasks);

                if (cmbFiltroPrioridad.SelectedItem is ComboBoxItem item && item.Content.ToString() != "Todas")
                {
                    if (Enum.TryParse(item.Content.ToString(), out TaskPriority p))
                        todas = todas.Where(t => t.Priority == p).ToList();
                }

                gridTareas.ItemsSource = todas;

                int total = todas.Count;
                int done = todas.Count(t => t.Status == TaskStatus.Completado);
                double pct = total > 0 ? (double)done / total * 100 : 0;

                lblTotalTareas.Text = total.ToString();
                lblPorcentaje.Text = $"{pct:F0}%"; // Sin decimales queda más limpio en la tarjeta

                GenerarGrafico(todas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void GenerarGrafico(List<TaskModel> tareas)
        {
            try
            {
                chartKanban.Series["Series1"].Points.Clear();

                int countPend = tareas.Count(t => t.Status == TaskStatus.Pendiente);
                int countProg = tareas.Count(t => t.Status == TaskStatus.EnProceso);
                int countDone = tareas.Count(t => t.Status == TaskStatus.Completado);
                int countBlock = tareas.Count(t => t.Status == TaskStatus.Bloqueado);

                string tipo = (cmbTipoGrafico.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Donut";
                bool mostrarCeros = !tipo.Contains("Donut");

                // COLORES PASTEL BONITOS
                PonerPunto("Pendiente", countPend, "#FFCDD2", mostrarCeros);   // Rosa palo
                PonerPunto("En Proceso", countProg, "#BBDEFB", mostrarCeros);  // Azul bebé
                PonerPunto("Completado", countDone, "#C8E6C9", mostrarCeros);  // Verde menta
                PonerPunto("Bloqueado", countBlock, "#FFE0B2", mostrarCeros);  // Melocotón

                chartKanban.Update();
            }
            catch { }
        }

        private void PonerPunto(string label, int val, string hexColor, bool mostrarSiCero)
        {
            if (val > 0 || mostrarSiCero)
            {
                int p = chartKanban.Series["Series1"].Points.AddXY(label, val);
                chartKanban.Series["Series1"].Points[p].Color = ColorTranslator.FromHtml(hexColor);
                chartKanban.Series["Series1"].Points[p].LegendText = label;

                if (val > 0)
                    chartKanban.Series["Series1"].Points[p].Label = "#VALY";
                else
                    chartKanban.Series["Series1"].Points[p].Label = "";
            }
        }

        private void cmbFiltroPrioridad_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_viewModel != null) CargarDatos();
        }

        private void cmbTipoGrafico_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (chartKanban == null || chartKanban.Series.Count == 0) return;

            var item = cmbTipoGrafico.SelectedItem as ComboBoxItem;
            string tipo = item?.Content.ToString();

            switch (tipo)
            {
                case "Donut (Circular)": chartKanban.Series["Series1"].ChartType = SeriesChartType.Doughnut; break;
                case "Columnas (Vertical)": chartKanban.Series["Series1"].ChartType = SeriesChartType.Column; break;
                case "Barras (Horizontal)": chartKanban.Series["Series1"].ChartType = SeriesChartType.Bar; break;
                case "Áreas": chartKanban.Series["Series1"].ChartType = SeriesChartType.Area; break;
                default: chartKanban.Series["Series1"].ChartType = SeriesChartType.Doughnut; break;
            }

            if (_viewModel != null) CargarDatos();
        }

        private void btnExportar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {
                    panelBotones.Visibility = Visibility.Collapsed;
                    printDialog.PrintVisual(this, "Informe Kanban");
                    panelBotones.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message);
                panelBotones.Visibility = Visibility.Visible;
            }
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e) => Close();
    }
}