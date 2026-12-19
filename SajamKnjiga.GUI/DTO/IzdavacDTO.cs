using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    // Referenca: MVCExample, GUI/DTO/VehicleDTO.cs
    public class IzdavacDTO : INotifyPropertyChanged
    {
        private int sifra;
        public int Sifra
        {
            get { return sifra; }
            set
            {
                if (value != sifra)
                {
                    sifra = value;
                    OnPropertyChanged();
                }
            }
        }

        private string naziv = "";
        public string Naziv
        {
            get { return naziv; }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged();
                }
            }
        }

        private string lkSefa = "";
        public string LkSefa
        {
            get { return lkSefa; }
            set
            {
                if (value != lkSefa)
                {
                    lkSefa = value;
                    OnPropertyChanged();
                }
            }
        }

        // Konstruktor za dodavanje novog izdavaca
        public IzdavacDTO()
        {
        }

        // Konstruktor za prikaz i izmenu izdavaca
        public IzdavacDTO(Izdavac izdavac)
        {
            sifra = izdavac.Sifra;
            naziv = izdavac.Naziv;
            lkSefa = izdavac.LkSefa;
        }

        // Pretvaranje DTO objekta u Model
        public Izdavac ToIzdavac(Autor sef)
        {
            if (sef == null || sef.LK != LkSefa)
            {
                throw new InvalidOperationException(
                    "Neispravan sef izdavaca.");
            }

            Izdavac izdavac = new Izdavac
            {
                Sifra = Sifra,
                Naziv = Naziv
            };

            if (!izdavac.PostaviSefa(sef))
            {
                throw new InvalidOperationException(
                    "Sef mora imati najmanje 5 godina iskustva.");
            }

            return izdavac;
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