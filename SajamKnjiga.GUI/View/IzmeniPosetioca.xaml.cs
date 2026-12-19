using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class IzmeniPosetioca : Window
    {
        public PosetilacDTO Posetilac { get; set; }

        public StatusPosetioca[] Statusi { get; set; }

        public ObservableCollection<KupovinaDTO> KupljeneKnjige
        {
            get;
            set;
        } = new ObservableCollection<KupovinaDTO>();

        public ObservableCollection<KnjigaNaListiZeljaDTO> ListaZelja
        {
            get;
            set;
        } = new ObservableCollection<KnjigaNaListiZeljaDTO>();

        public KnjigaNaListiZeljaDTO? IzabranaZelja { get; set; }

        private readonly PosetilacController posetilacController;

        public IzmeniPosetioca(
            PosetilacController posetilacController,
            Posetilac posetilac)
        {
            InitializeComponent();

            this.posetilacController = posetilacController;

            Posetilac = new PosetilacDTO(posetilac);

            Statusi = Enum.GetValues<StatusPosetioca>();

            DataContext = this;

            OsveziListe();

            Posetilac.PropertyChanged += Posetilac_PropertyChanged;

            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        // OSVEZAVANJE LISTA

        private void OsveziListe()
        {
            Posetilac aktuelniPosetilac =
                posetilacController.DobaviPosetioca(
                    Posetilac.BrojClanskeKarte);

            if (aktuelniPosetilac == null)
            {
                return;
            }

            KupljeneKnjige.Clear();

            foreach (Kupovina kupovina in aktuelniPosetilac.Kupovine)
            {
                KupljeneKnjige.Add(new KupovinaDTO(kupovina));
            }

            ListaZelja.Clear();

            foreach (Knjiga knjiga in aktuelniPosetilac.ListaZelja)
            {
                ListaZelja.Add(new KnjigaNaListiZeljaDTO(knjiga));
            }

            Posetilac.ProsecnaOcenaRecenzija =
                aktuelniPosetilac.ProsecnaOcenaRecenzija;
        }

        // DODAVANJE NA LISTU ZELJA

        private void DodajZelju_Click(object sender, RoutedEventArgs e)
        {
            var dostupneKnjige = posetilacController
                .DobaviDostupneKnjige(Posetilac.BrojClanskeKarte)
                .Select(k => new KnjigaNaListiZeljaDTO(k))
                .ToList();

            if (dostupneKnjige.Count == 0)
            {
                MessageBox.Show("Nema dostupnih knjiga za dodavanje.");
                return;
            }

            DodajNaListuZelja prozor =
                new DodajNaListuZelja(dostupneKnjige);

            prozor.Owner = this;

            if (prozor.ShowDialog() == true &&
                prozor.IzabranaKnjiga != null)
            {
                bool dodata = posetilacController.DodajNaListuZelja(
                    Posetilac.BrojClanskeKarte,
                    prozor.IzabranaKnjiga.ISBN);

                if (dodata)
                {
                    OsveziListe();
                }
                else
                {
                    MessageBox.Show("Knjiga nije dodata na listu želja.");
                }
            }
        }

        // UKLANJANJE SA LISTE ZELJA

        private void UkloniZelju_Click(object sender, RoutedEventArgs e)
        {
            if (IzabranaZelja == null)
            {
                MessageBox.Show("Izaberite knjigu za uklanjanje.");
                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                "Da li želite da uklonite knjigu sa liste želja?",
                "Uklanjanje knjige",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (rezultat == MessageBoxResult.Yes)
            {
                bool uklonjena = posetilacController.UkloniSaListeZelja(
                    Posetilac.BrojClanskeKarte,
                    IzabranaZelja.ISBN);

                if (uklonjena)
                {
                    OsveziListe();
                }
                else
                {
                    MessageBox.Show("Knjiga nije uklonjena.");
                }
            }
        }

        // KUPOVINA

        private void Kupovina_Click(object sender, RoutedEventArgs e)
        {
            if (IzabranaZelja == null)
            {
                MessageBox.Show("Izaberite knjigu za kupovinu.");
                return;
            }

            Posetilac aktuelniPosetilac =
                posetilacController.DobaviPosetioca(
                    Posetilac.BrojClanskeKarte);

            if (aktuelniPosetilac == null)
            {
                MessageBox.Show("Posetilac nije pronađen.");
                return;
            }

            Knjiga? knjiga = aktuelniPosetilac.ListaZelja
                .FirstOrDefault(k => k.ISBN == IzabranaZelja.ISBN);

            if (knjiga == null)
            {
                MessageBox.Show("Knjiga nije pronađena.");
                return;
            }

            DodajKupovinu prozor =
                new DodajKupovinu(aktuelniPosetilac, knjiga);

            prozor.Owner = this;

            if (prozor.ShowDialog() == true)
            {
                Kupovina kupovina = prozor.Kupovina.ToKupovina(
                    aktuelniPosetilac, knjiga);

                bool evidentirana =
                    posetilacController.EvidentirajKupovinu(kupovina);

                if (evidentirana)
                {
                    OsveziListe();

                    MessageBox.Show("Kupovina je uspešno evidentirana.");
                }
                else
                {
                    MessageBox.Show("Kupovina nije evidentirana.");
                }
            }
        }

        // VALIDACIJA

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

        // IZMENA POSETIOCA

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidanUnos())
            {
                return;
            }

            bool izmenjen = posetilacController.IzmeniPosetioca(
                Posetilac.ToPosetilac());

            if (izmenjen)
            {
                DialogResult = true;
            }
            else
            {
                MessageBox.Show("Posetilac nije pronađen.");
            }
        }
    }
}