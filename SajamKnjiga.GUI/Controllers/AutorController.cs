using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;
using System.Linq;
using System;

namespace SajamKnjiga.GUI.Controllers
{
    public class AutorController
    {
        private readonly AutorService autorService;

        private readonly PovezivanjeEntiteta povezivanje;

        public AutorController(PovezivanjeEntiteta povezivanje)
        {
            autorService = povezivanje.AutoriServis;
            this.povezivanje = povezivanje;
        }

        public List<Autor> DobaviSveAutore()
        {
            return autorService.DobaviSveAutore();
        }

        public Autor DobaviAutora(string lk)
        {
            return autorService.DobaviAutora(lk);
        }

        public bool DodajAutora(Autor autor)
        {
            if (autorService.PostojiLiAutor(autor.LK))
                return false;

            autorService.DodajAutora(autor);
            return true;
        }

        public bool IzmeniAutora(Autor autor)
        {
            if (!autorService.PostojiLiAutor(autor.LK))
                return false;

            autorService.IzmeniAutora(autor);
            return true;
        }

        public bool ObrisiAutora(string lk)
        {
            Autor autor = autorService.DobaviAutora(lk);

            if (autor == null)
                return false;

            // Autor ne sme imati knjige.
            bool imaKnjige = povezivanje.KnjigeServis
                .DobaviSveKnjige()
                .Any(k => k.LkAutora.Contains(lk));

            if (imaKnjige)
                return false;

            // Autor ne sme biti sef izdavaca.
            bool jesteSef = povezivanje.IzdavaciServis
                .DobaviSveIzdavace()
                .Any(i => i.LkSefa == lk);

            if (jesteSef)
                return false;

            autorService.ObrisiAutora(lk);
            return true;
        }

        public void Subscribe(IObserver observer)
        {
            autorService.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            autorService.Unsubscribe(observer);
        }

        public List<Autor> PretraziAutore(string upit)
        {
            var svi = autorService.DobaviSveAutore();

            if (string.IsNullOrWhiteSpace(upit))
                return svi.ToList();

            string[] delovi = upit.Split(',')
                .Select(x => x.Trim())
                .ToArray();

            if (delovi.Length < 1 || delovi.Length > 2 ||
                delovi.Any(string.IsNullOrWhiteSpace))
                return new List<Autor>();

            if (delovi.Length == 1)
            {
                return svi.Where(a =>
                    a.Prezime.Contains(delovi[0],
                        StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return svi.Where(a =>
                a.Prezime.Contains(delovi[0],
                    StringComparison.OrdinalIgnoreCase)
                && a.Ime.Contains(delovi[1],
                    StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Autor> SortirajAutore(
            IEnumerable<Autor> autori,
            string kriterijum,
            bool rastuce = true)
        {
            var sortirani = kriterijum.ToLowerInvariant() switch
            {
                "ime" => autori.OrderBy(a => a.Ime),
                "prezime" => autori.OrderBy(a => a.Prezime),
                "email" => autori.OrderBy(a => a.E_mail),
                _ => autori.OrderBy(a => a.Prezime)
            };

            return rastuce
                ? sortirani.ToList()
                : sortirani.Reverse().ToList();
        }
    }
}