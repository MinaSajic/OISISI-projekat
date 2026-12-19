using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class KnjigaNaListiZeljaDTO
    {
        public string ISBN { get; }
        public string Naziv { get; }
        public int Cena { get; }

        public KnjigaNaListiZeljaDTO(Knjiga knjiga)
        {
            ISBN = knjiga.ISBN;
            Naziv = knjiga.Naziv;
            Cena = knjiga.Cena;
        }
    }
}