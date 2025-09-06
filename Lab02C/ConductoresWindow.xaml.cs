using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab02C
{
    public partial class ConductoresWindow : Window
    {
        public class Conductor
        {
            public string PesoMaximo { get; set; }
            public string Placa { get; set; }
            public string PesoVacio { get; set; }
        }

        public ConductoresWindow()
        {
            InitializeComponent();
            CargarConductores();
        }

        private void CargarConductores()
        {
            var lista = new List<Conductor>
            {
                new Conductor { PesoMaximo = "5000", Placa = "ABC-123", PesoVacio = "1200" },
                new Conductor { PesoMaximo = "6000", Placa = "XYZ-987", PesoVacio = "1500" }
            };

            dgConductores.ItemsSource = lista;
        }
    }
}
