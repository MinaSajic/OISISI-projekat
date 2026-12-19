using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;
using System.Linq;
using System;

namespace SajamKnjiga.GUI.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaService knjigaService;

        private readonly PovezivanjeEntiteta povezivanje;

        public KnjigaController(PovezivanjeEntiteta povezivanje)
        {
            knjigaService = povezivanje.KnjigeServis;
            this.povezivanje = povezivanje;
        }

        public List<Knjiga> DobaviSveKnjige()
        {
            return knjigaService.DobaviSveKnjige();
        }

        public Knjiga DobaviKnjigu(string isbn)
        {
            return knjigaService.DobaviKnjigu(isbn);
        }

        public bool DodajKnjigu(Knjiga knjiga)
        {
            return knjigaService.DodavanjeKnjige(knjiga);
        }

        public bool IzmeniKnjigu(Knjiga knjiga)
        {
            return knjigaService.IzmeniKnjigu(knjiga);
        }

        public bool ObrisiKnjigu(string isbn)
        {
            Knjiga knjiga = knjigaService.DobaviKnjigu(isbn);

            if (knjiga == null)
                return false;

            // Provera da li knjiga ima autore.
            if (knjiga.LkAutora.Count > 0)
                return false;

            // Provera veze sa izdavacem.
            if (knjiga.SifraIzdavaca != 0)
                return false;

            // Provera da li je knjiga kupljena.
            bool kupljena = povezivanje.KupovineServis
                .DobaviSveKupovine()
                .Any(k => k.Knjiga?.ISBN == isbn);

            if (kupljena)
                return false;

            // Provera da li je knjiga na necijoj listi zelja.
            bool naListiZelja = povezivanje.PosetiociServis
                .DobaviSvePosetioce()
                .Any(p => p.IsbnKnjigaNaListiZelja.Contains(isbn));

            if (naListiZelja)
                return false;

            return knjigaService.IzbrisiKnjigu(isbn);
        }

        public void Subscribe(IObserver observer)
        {
            knjigaService.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            knjigaService.Unsubscribe(observer);
        }

        public List<Knjiga> PretraziKnjige(string upit)
        {
            var sve = knjigaService.DobaviSveKnjige();

            if (string.IsNullOrWhiteSpace(upit))
                return sve.ToList();

            upit = upit.Trim();

            return sve.Where(k =>
                k.Naziv.Contains(upit,
                    StringComparison.OrdinalIgnoreCase)
                || k.ISBN.Contains(upit,
                    StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Knjiga> SortirajKnjige(
            IEnumerable<Knjiga> knjige,
            string kriterijum,
            bool rastuce = true)
        {
            var sortirane = kriterijum.ToLowerInvariant() switch
            {
                "isbn" => knjige.OrderBy(k => k.ISBN),
                "naziv" => knjige.OrderBy(k => k.Naziv),
                "cena" => knjige.OrderBy(k => k.Cena),
                "godina" => knjige.OrderBy(k => k.GodinaIzdanja),
                "zanr" => knjige.OrderBy(k => k.Zanr),
                _ => knjige.OrderBy(k => k.Naziv)
            };

            return rastuce
                ? sortirane.ToList()
                : sortirane.Reverse().ToList();
        }
    }
}