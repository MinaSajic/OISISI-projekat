using System;
using System.ComponentModel;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class DodajKupovinu : Window
    {
        public KupovinaDTO Kupovina { get; set; }

        public int[] Ocene { get; set; }

        public DodajKupovinu(Posetilac posetilac, Knjiga knjiga)
        {
            InitializeComponent();

            Kupovina = new KupovinaDTO(new Kupovina
            {
                Posetilac = posetilac,
                Knjiga = knjiga,
                DatumKupovine = DateOnly.FromDateTime(DateTime.Today),
                Ocena = 1,
                Komentar = ""
            });

            Ocene = new int[] { 1, 2, 3, 4, 5 };

            DataContext = this;

            Kupovina.PropertyChanged += Kupovina_PropertyChanged;

            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private void Kupovina_PropertyChanged(
            object? sender, PropertyChangedEventArgs e)
        {
            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private bool ValidanUnos()
        {
            return Kupovina.DatumKupovine.HasValue

                && Kupovina.DatumKupovine.Value.Date <= DateTime.Today

                && Kupovina.Ocena >= 1
                && Kupovina.Ocena <= 5

                && !Kupovina.Komentar.Contains('|')
                && !Kupovina.Komentar.Contains('\n')
                && !Kupovina.Komentar.Contains('\r');
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (ValidanUnos())
            {
                DialogResult = true;
            }
        }
    }
}