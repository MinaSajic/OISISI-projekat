using System;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using System.ComponentModel;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    // Referenca: MVCExample, GUI/View/AddVehicle.xaml.cs
    public partial class DodajPosetioca : Window
    {
        public PosetilacDTO Posetilac { get; set; }

        public StatusPosetioca[] Statusi { get; set; }

        private readonly PosetilacController posetilacController;

        public DodajPosetioca(PosetilacController posetilacController)
        {
            InitializeComponent();

            this.posetilacController = posetilacController;

            Posetilac = new PosetilacDTO();

            Statusi = Enum.GetValues<StatusPosetioca>();

            DataContext = this;

            Posetilac.PropertyChanged += Posetilac_PropertyChanged;
        }

        private void Posetilac_PropertyChanged(
            object? sender, PropertyChangedEventArgs e)
        {
            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private bool ValidnoPolje(string vrednost)
        {
            return !string.IsNullOrWhiteSpace(vrednost)
                && !vrednost.Contains('|')
                && !vrednost.Contains('\n')
                && !vrednost.Contains('\r');
        }

        private bool ValidanUnos()
        {
            return ValidnoPolje(Posetilac.Ime)
                && ValidnoPolje(Posetilac.Prezime)

                && Posetilac.DatumRodjenja.HasValue
                && Posetilac.DatumRodjenja.Value.Date <= DateTime.Today

                && ValidnoPolje(Posetilac.Ulica)
                && ValidnoPolje(Posetilac.Broj)
                && ValidnoPolje(Posetilac.Grad)
                && ValidnoPolje(Posetilac.Drzava)

                && ValidnoPolje(Posetilac.KontaktTelefon)
                && Regex.IsMatch(Posetilac.KontaktTelefon,
                                 @"^\+?[0-9][0-9 /()-]*$")

                && ValidnoPolje(Posetilac.Email)
                && MailAddress.TryCreate(Posetilac.Email, out _)

                && ValidnoPolje(Posetilac.BrojClanskeKarte)

                && int.TryParse(Posetilac.TrenutnaGodinaClanstva,
                                out int godina)
                && godina > 0;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidanUnos())
            {
                return;
            }

            bool dodat = posetilacController.DodajPosetioca(
                Posetilac.ToPosetilac());

            if (dodat)
            {
                DialogResult = true;
            }
            else
            {
                MessageBox.Show(
                    "Posetilac sa tim brojem članske karte već postoji.",
                    "Greška");
            }
        }
    }
}