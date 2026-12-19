
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged
    {
        private string isbn = "";
        private string naziv = "";
        private string zanr = "";
        private int godinaIzdanja;
        private int cena;
        private int brojStrana;

        public string ISBN
        {
            get => isbn;
            set { isbn = value; OnPropertyChanged(); }
        }

        public string Naziv
        {
            get => naziv;
            set { naziv = value; OnPropertyChanged(); }
        }

        public string Zanr
        {
            get => zanr;
            set { zanr = value; OnPropertyChanged(); }
        }

        public int GodinaIzdanja
        {
            get => godinaIzdanja;
            set { godinaIzdanja = value; OnPropertyChanged(); }
        }

        public int Cena
        {
            get => cena;
            set { cena = value; OnPropertyChanged(); }
        }

        public int BrojStrana
        {
            get => brojStrana;
            set { brojStrana = value; OnPropertyChanged(); }
        }

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga knjiga)
        {
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Zanr = knjiga.Zanr;
            GodinaIzdanja = knjiga.GodinaIzdanja;
            Cena = knjiga.Cena;
            BrojStrana = knjiga.BrojStrana;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga
            {
                ISBN = ISBN,
                Naziv = Naziv,
                Zanr = Zanr,
                GodinaIzdanja = GodinaIzdanja,
                Cena = Cena,
                BrojStrana = BrojStrana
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