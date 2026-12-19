using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class AutorDTO : INotifyPropertyChanged
    {
        private string ime = "";
        private string prezime = "";
        private DateTime? datumRodjenja;
        private string ulica = "";
        private string broj = "";
        private string grad = "";
        private string drzava = "";
        private string telefon = "";
        private string email = "";
        private string lk = "";
        private int godineIskustva;

        public string Ime
        {
            get => ime;
            set { ime = value; OnPropertyChanged(); }
        }

        public string Prezime
        {
            get => prezime;
            set { prezime = value; OnPropertyChanged(); }
        }

        public DateTime? DatumRodjenja
        {
            get => datumRodjenja;
            set { datumRodjenja = value; OnPropertyChanged(); }
        }

        public string Ulica
        {
            get => ulica;
            set { ulica = value; OnPropertyChanged(); OnPropertyChanged(nameof(PunaAdresa)); }
        }

        public string Broj
        {
            get => broj;
            set { broj = value; OnPropertyChanged(); OnPropertyChanged(nameof(PunaAdresa)); }
        }

        public string Grad
        {
            get => grad;
            set { grad = value; OnPropertyChanged(); OnPropertyChanged(nameof(PunaAdresa)); }
        }

        public string Drzava
        {
            get => drzava;
            set { drzava = value; OnPropertyChanged(); OnPropertyChanged(nameof(PunaAdresa)); }
        }

        public string PunaAdresa => $"{Ulica} {Broj}, {Grad}, {Drzava}";

        public string Telefon
        {
            get => telefon;
            set { telefon = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => email;
            set { email = value; OnPropertyChanged(); }
        }

        public string LK
        {
            get => lk;
            set { lk = value; OnPropertyChanged(); }
        }

        public int GodineIskustva
        {
            get => godineIskustva;
            set { godineIskustva = value; OnPropertyChanged(); }
        }

        public AutorDTO() { }

        public AutorDTO(Autor autor)
        {
            Ime = autor.Ime;
            Prezime = autor.Prezime;
            DatumRodjenja = autor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);

            Ulica = autor.Adresa?.Ulica ?? "";
            Broj = autor.Adresa?.Broj ?? "";
            Grad = autor.Adresa?.Grad ?? "";
            Drzava = autor.Adresa?.Drzava ?? "";

            Telefon = autor.Telefon;
            Email = autor.E_mail;
            LK = autor.LK;
            GodineIskustva = autor.GodineIskustva;
        }

        public Autor ToAutor()
        {
            if (!DatumRodjenja.HasValue)
                throw new InvalidOperationException("Datum rođenja je obavezan.");

            return new Autor
            {
                Ime = Ime,
                Prezime = Prezime,
                DatumRodjenja = DateOnly.FromDateTime(DatumRodjenja.Value),
                Adresa = new Adresa
                {
                    Ulica = Ulica,
                    Broj = Broj,
                    Grad = Grad,
                    Drzava = Drzava
                },
                Telefon = Telefon,
                E_mail = Email,
                LK = LK,
                GodineIskustva = GodineIskustva
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this, new PropertyChangedEventArgs(propertyName));
        }
    }
}