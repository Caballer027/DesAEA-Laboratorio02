using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab02C
{
    public partial class CamionesWindow : Window
    {
        // Clase para almacenar datos de camiones
        public class Camion
        {
            public string PesoMaximo { get; set; }
            public string Placa { get; set; }
            public string PesoVacio { get; set; }
        }

        private List<Camion> listaCamiones = new List<Camion>();

        public CamionesWindow()
        {
            InitializeComponent();
            dgCamiones.ItemsSource = listaCamiones;
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPesoMaximo.Text) ||
                string.IsNullOrWhiteSpace(txtPlaca.Text) ||
                string.IsNullOrWhiteSpace(txtPesoVacio.Text))
            {
                MessageBox.Show("Completa todos los campos.", "Validación",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Camion nuevo = new Camion
            {
                PesoMaximo = txtPesoMaximo.Text,
                Placa = txtPlaca.Text,
                PesoVacio = txtPesoVacio.Text
            };

            listaCamiones.Add(nuevo);
            dgCamiones.Items.Refresh();

            MessageBox.Show("Camión registrado correctamente.", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);

            LimpiarFormulario();
        }

        private void LimpiarFormulario()
        {
            txtPesoMaximo.Clear();
            txtPlaca.Clear();
            txtPesoVacio.Clear();
        }
    }
}
