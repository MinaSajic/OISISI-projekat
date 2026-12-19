using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    // Referenca: MVCExample, GUI/DTO/VehicleDTO.cs
    public class KupovinaDTO : INotifyPropertyChanged
    {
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

        private string isbn = "";
        public string ISBN
        {
            get { return isbn; }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged();
                }
            }
        }

        private DateTime? datumKupovine;
        public DateTime? DatumKupovine
        {
            get { return datumKupovine; }
            set
            {
                if (value != datumKupovine)
                {
                    datumKupovine = value;
                    OnPropertyChanged();
                }
            }
        }

        private int ocena;
        public int Ocena
        {
            get { return ocena; }
            set
            {
                if (value != ocena)
                {
                    ocena = value;
                    OnPropertyChanged();
                }
            }
        }

        private string komentar = "";
        public string Komentar
        {
            get { return komentar; }
            set
            {
                if (value != komentar)
                {
                    komentar = value;
                    OnPropertyChanged();
                }
            }
        }

        public string NazivKnjige { get; private set; } = "";

        public int Cena { get; private set; }

        // Konstruktor za dodavanje nove kupovine
        public KupovinaDTO()
        {
        }

        // Konstruktor za prikaz i izmenu kupovine
        public KupovinaDTO(Kupovina kupovina)
        {
            brojClanskeKarte = kupovina.Posetilac.BrojClanskeKarte;
            isbn = kupovina.Knjiga.ISBN;

            datumKupovine = kupovina.DatumKupovine
                .ToDateTime(TimeOnly.MinValue);

            ocena = kupovina.Ocena;
            komentar = kupovina.Komentar;

            NazivKnjige = kupovina.Knjiga.Naziv;
            Cena = kupovina.Knjiga.Cena;
        }

        // Pretvaranje DTO objekta u Model
        public Kupovina ToKupovina(Posetilac posetilac, Knjiga knjiga)
        {
            if (!DatumKupovine.HasValue)
            {
                throw new InvalidOperationException(
                    "Datum kupovine je obavezan.");
            }

            if (Ocena < 1 || Ocena > 5)
            {
                throw new InvalidOperationException(
                    "Ocena mora biti između 1 i 5.");
            }

            if (posetilac.BrojClanskeKarte != BrojClanskeKarte ||
                knjiga.ISBN != ISBN)
            {
                throw new InvalidOperationException(
                    "Posetilac ili knjiga se ne podudaraju.");
            }

            return new Kupovina
            {
                Posetilac = posetilac,
                Knjiga = knjiga,

                DatumKupovine = DateOnly.FromDateTime(
                    DatumKupovine.Value),

                Ocena = Ocena,
                Komentar = Komentar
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