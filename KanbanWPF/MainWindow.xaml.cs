using System.Windows;
using KanbanWPF.Vistas; // IMPORTANTE para encontrar InformeWindow

namespace KanbanWPF
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            this.DataContext = _viewModel;
        }

        private void BtnInforme_Click(object sender, RoutedEventArgs e)
        {
            InformeWindow ventana = new InformeWindow(_viewModel);
            ventana.ShowDialog();
        }
    }
}