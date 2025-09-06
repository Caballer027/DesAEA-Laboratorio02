using System.Windows;

namespace Lab02C
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
        }

        // ======================
        // OPERACIONES
        // ======================
        private void Ingresos_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Ingresos - Aquí iría la lógica de registro de ingresos.");
        }

        private void Salidas_Click(object sender, RoutedEventArgs e)
        {
            // Abre la ventana de registro de salidas
            SalidaWindow w = new SalidaWindow();
            w.ShowDialog();
        }

        // ======================
        // MANTENIMIENTOS
        // ======================
        private void Conductores_Click(object sender, RoutedEventArgs e)
        {
            // Abre la ventana con la lista de conductores
            ConductoresWindow w = new ConductoresWindow();
            w.ShowDialog();
        }

        private void Transportistas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Mantenimiento de Transportistas.");
        }

        private void Camiones_Click(object sender, RoutedEventArgs e)
        {
            // Abre la ventana de registro de camiones
            CamionesWindow w = new CamionesWindow();
            w.ShowDialog();
        }

        private void Productos_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Mantenimiento de Productos.");
        }

        // ======================
        // REPORTES
        // ======================
        private void Cargas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reporte de Cargas.");
        }

        private void ReporteIngresos_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reporte de Ingresos.");
        }

        private void ReporteSalidas_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Reporte de Salidas.");
        }

        // ======================
        // SALIR
        // ======================
        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            // Cierra el menú y vuelve al login
            MainWindow login = new MainWindow();
            login.Show();
            this.Close();
        }
    }
}
