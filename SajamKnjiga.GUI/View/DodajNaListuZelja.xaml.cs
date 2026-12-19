using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class DodajNaListuZelja : Window
    {
        public List<KnjigaNaListiZeljaDTO> DostupneKnjige
        {
            get;
            set;
        }

        public KnjigaNaListiZeljaDTO? IzabranaKnjiga
        {
            get;
            set;
        }

        public DodajNaListuZelja(
            List<KnjigaNaListiZeljaDTO> dostupneKnjige)
        {
            InitializeComponent();

            DostupneKnjige = dostupneKnjige;

            DataContext = this;
        }

        private void Knjiga_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (PotvrdiDugme != null)
            {
                PotvrdiDugme.IsEnabled =
                    ((DataGrid)sender).SelectedItem != null;
            }
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (IzabranaKnjiga == null)
            {
                MessageBox.Show("Izaberite knjigu.");
                return;
            }

            DialogResult = true;
        }
    }
}