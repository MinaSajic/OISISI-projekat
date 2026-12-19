using System;
using System.ComponentModel;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class DodajIzmeniAutora : Window
    {
        public AutorDTO Autor { get; set; }

        private readonly AutorController autorController;
        private readonly SajamKnjiga.Core.Models.Autor? originalniAutor;
        private readonly bool izmena;

        // Konstruktor za DODAVANJE
        public DodajIzmeniAutora(AutorController controller)
        {
            InitializeComponent();

            autorController = controller;
            Autor = new AutorDTO();
            izmena = false;

            DataContext = this;

            Autor.PropertyChanged += Autor_PropertyChanged;
        }

        // Konstruktor za IZMENU
        public DodajIzmeniAutora(
            AutorController controller,
            SajamKnjiga.Core.Models.Autor postojeciAutor)
        {
            InitializeComponent();

            autorController = controller;
            originalniAutor = postojeciAutor;
            Autor = new AutorDTO(postojeciAutor);
            IskustvoPolje.Text = Autor.GodineIskustva.ToString();
            izmena = true;

            Title = "Izmena autora";
            LKPolje.IsReadOnly = true;

            DataContext = this;

            Autor.PropertyChanged += Autor_PropertyChanged;
            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private void Autor_PropertyChanged(
            object? sender, PropertyChangedEventArgs e)
        {
            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private bool ValidnoPolje(string? tekst)
        {
            return !string.IsNullOrWhiteSpace(tekst)
                && !tekst.Contains('|')
                && !tekst.Contains('\n')
                && !tekst.Contains('\r');
        }

        private bool ValidanUnos()
        {
            return ValidnoPolje(Autor.Ime)
                && ValidnoPolje(Autor.Prezime)

                && Autor.DatumRodjenja.HasValue
                && Autor.DatumRodjenja.Value.Date <= DateTime.Today

                && ValidnoPolje(Autor.Ulica)
                && ValidnoPolje(Autor.Broj)
                && ValidnoPolje(Autor.Grad)
                && ValidnoPolje(Autor.Drzava)

                && ValidnoPolje(Autor.Telefon)
                && Regex.IsMatch(
                    Autor.Telefon, @"^\+?[0-9][0-9 /()-]*$")

                && ValidnoPolje(Autor.Email)
                && MailAddress.TryCreate(Autor.Email, out _)

                && ValidnoPolje(Autor.LK)
                && int.TryParse(IskustvoPolje.Text, out int iskustvo)
                && iskustvo >= 0
                && iskustvo <= 100;
        }

        private void IskustvoPolje_TextChanged(
            object sender,
            System.Windows.Controls.TextChangedEventArgs e)
        {
            if (Autor == null || PotvrdiDugme == null)
                return;

            if (int.TryParse(IskustvoPolje.Text, out int iskustvo)
                && iskustvo >= 0
                && iskustvo <= 100)
            {
                Autor.GodineIskustva = iskustvo;
            }

            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private void Potvrdi_Click(
            object sender, RoutedEventArgs e)
        {
            if (!ValidanUnos())
                return;

            if (!izmena)
            {
                bool dodat = autorController.DodajAutora(
                    Autor.ToAutor());

                if (!dodat)
                {
                    MessageBox.Show(
                        "Autor sa tim brojem lične karte već postoji.",
                        "Greška",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                if (originalniAutor == null)
                    return;

                // Menjamo podatke postojećeg objekta.
                // Njegove veze sa knjigama ostaju sačuvane.
                originalniAutor.Ime = Autor.Ime;
                originalniAutor.Prezime = Autor.Prezime;
                originalniAutor.DatumRodjenja =
                    DateOnly.FromDateTime(Autor.DatumRodjenja!.Value);

                originalniAutor.Adresa ??= new Adresa();

                originalniAutor.Adresa.Ulica = Autor.Ulica;
                originalniAutor.Adresa.Broj = Autor.Broj;
                originalniAutor.Adresa.Grad = Autor.Grad;
                originalniAutor.Adresa.Drzava = Autor.Drzava;

                originalniAutor.Telefon = Autor.Telefon;
                originalniAutor.E_mail = Autor.Email;
                originalniAutor.GodineIskustva = Autor.GodineIskustva;

                bool izmenjen =
                    autorController.IzmeniAutora(originalniAutor);

                if (!izmenjen)
                {
                    MessageBox.Show(
                        "Autor nije pronađen.",
                        "Greška");
                    return;
                }
            }

            DialogResult = true;
        }
    }
}