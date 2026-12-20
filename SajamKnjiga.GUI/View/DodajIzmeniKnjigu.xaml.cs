using System;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class DodajIzmeniKnjigu : Window
    {
        public KnjigaDTO Knjiga { get; set; }

        private readonly KnjigaController knjigaController;
        private readonly SajamKnjiga.Core.Models.Knjiga? originalnaKnjiga;
        private readonly bool izmena;

        // Konstruktor za DODAVANJE
        public DodajIzmeniKnjigu(KnjigaController controller)
        {
            InitializeComponent();

            knjigaController = controller;
            Knjiga = new KnjigaDTO();
            izmena = false;

            DataContext = this;
        }

        // Konstruktor za IZMENU
        public DodajIzmeniKnjigu(
            KnjigaController controller,
            SajamKnjiga.Core.Models.Knjiga postojecaKnjiga)
        {
            InitializeComponent();

            knjigaController = controller;
            originalnaKnjiga = postojecaKnjiga;
            Knjiga = new KnjigaDTO(postojecaKnjiga);
            izmena = true;

            Title = "Izmena knjige";
            ISBNPolje.IsReadOnly = true;

            GodinaPolje.Text = Knjiga.GodinaIzdanja.ToString();
            CenaPolje.Text = Knjiga.Cena.ToString();
            BrojStranaPolje.Text = Knjiga.BrojStrana.ToString();

            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            // Provera tekstualnih podataka
            if (string.IsNullOrWhiteSpace(Knjiga.ISBN) ||
                string.IsNullOrWhiteSpace(Knjiga.Naziv) ||
                string.IsNullOrWhiteSpace(Knjiga.Zanr))
            {
                MessageBox.Show("Sva polja moraju biti popunjena.");
                return;
            }

            // Provera numerickih podataka
            if (!int.TryParse(GodinaPolje.Text, out int godina) ||
                godina <= 0 || godina > DateTime.Now.Year)
            {
                MessageBox.Show("Unesite ispravnu godinu izdanja.");
                return;
            }

            if (!int.TryParse(CenaPolje.Text, out int cena) ||
                cena <= 0)
            {
                MessageBox.Show("Cena mora biti pozitivan broj.");
                return;
            }

            if (!int.TryParse(BrojStranaPolje.Text, out int brojStrana) ||
                brojStrana <= 0)
            {
                MessageBox.Show("Broj strana mora biti pozitivan broj.");
                return;
            }

            Knjiga.GodinaIzdanja = godina;
            Knjiga.Cena = cena;
            Knjiga.BrojStrana = brojStrana;

            if (!izmena)
            {
                // DODAVANJE
                bool dodata =
                    knjigaController.DodajKnjigu(Knjiga.ToKnjiga());

                if (!dodata)
                {
                    MessageBox.Show(
                        "Knjiga sa ovim ISBN-om već postoji.",
                        "Greška",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                // IZMENA
                if (originalnaKnjiga == null)
                    return;

                // Menjamo samo osnovne podatke.
                // Veze sa autorima, izdavacem i kupovinama ostaju sacuvane.
                originalnaKnjiga.Naziv = Knjiga.Naziv;
                originalnaKnjiga.Zanr = Knjiga.Zanr;
                originalnaKnjiga.GodinaIzdanja = Knjiga.GodinaIzdanja;
                originalnaKnjiga.Cena = Knjiga.Cena;
                originalnaKnjiga.BrojStrana = Knjiga.BrojStrana;

                bool izmenjena =
                    knjigaController.IzmeniKnjigu(originalnaKnjiga);

                if (!izmenjena)
                {
                    MessageBox.Show("Knjiga nije pronađena.", "Greška");
                    return;
                }
            }

            DialogResult = true;
        }
    }
}