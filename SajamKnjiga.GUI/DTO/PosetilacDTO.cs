using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    // Referenca: MVCExample, GUI/DTO/VehicleDTO.cs
    public class PosetilacDTO : INotifyPropertyChanged
    {
        private string ime = "";
        public string Ime
        {
            get { return ime; }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged();
                }
            }
        }

        private string prezime = "";
        public string Prezime
        {
            get { return prezime; }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime? datumRodjenja;
        public DateTime? DatumRodjenja
        {
            get { return datumRodjenja; }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged();
                }
            }
        }

        private string ulica = "";
        public string Ulica
        {
            get { return ulica; }
            set
            {
                if (value != ulica)
                {
                    ulica = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PunaAdresa));
                }
            }
        }

        private string broj = "";
        public string Broj
        {
            get { return broj; }
            set
            {
                if (value != broj)
                {
                    broj = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PunaAdresa));
                }
            }
        }

        private string grad = "";
        public string Grad
        {
            get { return grad; }
            set
            {
                if (value != grad)
                {
                    grad = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PunaAdresa));
                }
            }
        }

        private string drzava = "";
        public string Drzava
        {
            get { return drzava; }
            set
            {
                if (value != drzava)
                {
                    drzava = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PunaAdresa));
                }
            }
        }

        public string PunaAdresa
        {
            get
            {
                return $"{Ulica} {Broj}, {Grad}, {Drzava}";
            }
        }

        private int idAdrese;

        private string kontaktTelefon = "";
        public string KontaktTelefon
        {
            get { return kontaktTelefon; }
            set
            {
                if (value != kontaktTelefon)
                {
                    kontaktTelefon = value;
                    OnPropertyChanged();
                }
            }
        }

        private string email = "";
        public string Email
        {
            get { return email; }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged();
                }
            }
        }

        private string brojClanskeKarte = "";
        public string BrojClanskeKarte
        {
            get { return brojClanskeKarte; }
            set
            {
                if (value != brojClanskeKarte)
                {
                    brojClanskeKarte = value;
                    OnPropertyChanged();
                }
            }
        }

        private string trenutnaGodinaClanstva = "";
        public string TrenutnaGodinaClanstva
        {
            get { return trenutnaGodinaClanstva; }
            set
            {
                if (value != trenutnaGodinaClanstva)
                {
                    trenutnaGodinaClanstva = value;
                    OnPropertyChanged();
                }
            }
        }

        private StatusPosetioca status;
        public StatusPosetioca Status
        {
            get { return status; }
            set
            {
                if (value != status)
                {
                    status = value;
                    OnPropertyChanged();
                }
            }
        }

        private double prosecnaOcenaRecenzija;
        public double ProsecnaOcenaRecenzija
        {
            get { return prosecnaOcenaRecenzija; }
            set
            {
                if (value != prosecnaOcenaRecenzija)
                {
                    prosecnaOcenaRecenzija = value;
                    OnPropertyChanged();
                }
            }
        }

        // Konstruktor za dodavanje novog posetioca
        public PosetilacDTO()
        {
        }

        // Konstruktor za prikaz i izmenu posetioca
        public PosetilacDTO(Posetilac posetilac)
        {
            ime = posetilac.Ime;
            prezime = posetilac.Prezime;

            datumRodjenja = posetilac.DatumRodjenja
                .ToDateTime(TimeOnly.MinValue);

            idAdrese = posetilac.Adresa.Id;
            ulica = posetilac.Adresa.Ulica;
            broj = posetilac.Adresa.Broj;
            grad = posetilac.Adresa.Grad;
            drzava = posetilac.Adresa.Drzava;

            kontaktTelefon = posetilac.KontaktTelefon;
            email = posetilac.Email;
            brojClanskeKarte = posetilac.BrojClanskeKarte;
            trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            status = posetilac.Status;
            prosecnaOcenaRecenzija = posetilac.ProsecnaOcenaRecenzija;
        }

        // Pretvaranje DTO objekta u Model
        public Posetilac ToPosetilac()
        {
            if (!DatumRodjenja.HasValue)
            {
                throw new InvalidOperationException("Datum rođenja je obavezan.");
            }

            return new Posetilac
            {
                Ime = Ime,
                Prezime = Prezime,

                DatumRodjenja = DateOnly.FromDateTime(
                    DatumRodjenja.Value),

                Adresa = new Adresa
                {
                    Id = idAdrese,
                    Ulica = Ulica,
                    Broj = Broj,
                    Grad = Grad,
                    Drzava = Drzava
                },

                KontaktTelefon = KontaktTelefon,
                Email = Email,
                BrojClanskeKarte = BrojClanskeKarte,
                TrenutnaGodinaClanstva = TrenutnaGodinaClanstva,
                Status = Status,
                ProsecnaOcenaRecenzija = ProsecnaOcenaRecenzija
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}