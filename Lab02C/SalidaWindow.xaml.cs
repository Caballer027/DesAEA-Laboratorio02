using System;
using System.Collections.Generic;
using System.Windows;

namespace Lab02C
{
    public partial class SalidaWindow : Window
    {
        // Clase para almacenar los datos de cada salida
        public class Salida
        {
            public string TipoDocumento { get; set; }
            public string NumeroDocumento { get; set; }
            public string Peso { get; set; }
            public string TipoAuto { get; set; }
            public string Transportista { get; set; }
            public DateTime Fecha { get; set; }
            public string PesoIngreso { get; set; }
            public string PesoSalida { get; set; }
        }

        // Lista en memoria para almacenar las salidas
        private List<Salida> listaSalidas = new List<Salida>();

        public SalidaWindow()
        {
            InitializeComponent();
            dgSalidas.ItemsSource = listaSalidas; // Vinculamos el DataGrid a la lista
        }

        private void Guardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validación rápida
                if (string.IsNullOrWhiteSpace(txtTipoDocumento.Text) ||
                    string.IsNullOrWhiteSpace(txtNumeroDocumento.Text))
                {
                    MessageBox.Show("Por favor, completa los campos obligatorios.",
                        "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Crear nueva salida
                Salida nueva = new Salida
                {
                    TipoDocumento = txtTipoDocumento.Text,
                    NumeroDocumento = txtNumeroDocumento.Text,
                    Peso = txtPeso.Text,
                    TipoAuto = txtTipoAuto.Text,
                    Transportista = txtTransportista.Text,
                    Fecha = dpFecha.SelectedDate ?? DateTime.Now,
                    PesoIngreso = txtPesoIngreso.Text,
                    PesoSalida = txtPesoSalida.Text
                };

                // Agregar a la lista y refrescar DataGrid
                listaSalidas.Add(nueva);
                dgSalidas.Items.Refresh();

                MessageBox.Show("Salida registrada correctamente.",
                    "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al guardar: " + ex.Message,
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtTipoDocumento.Clear();
            txtNumeroDocumento.Clear();
            txtPeso.Clear();
            txtTipoAuto.Clear();
            txtTransportista.Clear();
            dpFecha.SelectedDate = null;
            txtPesoIngreso.Clear();
            txtPesoSalida.Clear();
        }
    }
}
