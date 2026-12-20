using System;
using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.GUI.Controllers
{
    // Referenca: MVCExample, Controller/VehicleController.cs
    public class PosetilacController
    {
        private readonly PosetilacService posetilacService;
        private readonly PovezivanjeEntiteta povezivanje;
        private readonly EvidencijaKupovineService evidencijaKupovineService;
        private readonly ListaZeljaService listaZeljaService;

        public PosetilacController(PovezivanjeEntiteta povezivanje)
        {
            this.povezivanje = povezivanje;

            posetilacService = povezivanje.PosetiociServis;

            evidencijaKupovineService =
                new EvidencijaKupovineService(povezivanje);

            listaZeljaService =
                new ListaZeljaService(povezivanje);
        }

        public List<Posetilac> DobaviSvePosetioce()
        {
            return posetilacService.DobaviSvePosetioce();
        }

        public Posetilac DobaviPosetioca(string brojClanskeKarte)
        {
            return posetilacService.DobaviPosetioca(brojClanskeKarte);
        }

        public bool DodajPosetioca(Posetilac posetilac)
        {
            return posetilacService.DodajPosetioca(posetilac);
        }

        public bool IzmeniPosetioca(Posetilac posetilac)
        {
            return posetilacService.IzmeniPosetioca(posetilac);
        }

        public bool ObrisiPosetioca(string brojClanskeKarte)
        {
            return povezivanje.ObrisiPosetioca(brojClanskeKarte);
        }

        public bool EvidentirajKupovinu(Kupovina kupovina)
        {
            return evidencijaKupovineService
                .EvidentirajKupovinu(kupovina);
        }

        public List<Knjiga> DobaviDostupneKnjige(
            string brojClanskeKarte)
        {
            return listaZeljaService.DobaviDostupneKnjige(
                brojClanskeKarte);
        }

        public bool DodajNaListuZelja(
            string brojClanskeKarte, string isbn)
        {
            return listaZeljaService.DodajNaListuZelja(
                brojClanskeKarte, isbn);
        }

        public bool UkloniSaListeZelja(
            string brojClanskeKarte, string isbn)
        {
            return listaZeljaService.UkloniSaListeZelja(
                brojClanskeKarte, isbn);
        }

        // PRETRAGA POSETILACA

        public List<Posetilac> PretraziPosetioce(string upit)
        {
            List<Posetilac> svi = DobaviSvePosetioce();

            if (string.IsNullOrWhiteSpace(upit))
            {
                return svi;
            }

            string[] reci = upit.Split(',')
                .Select(r => r.Trim())
                .ToArray();

            if (reci.Length > 3 || reci.Any(r => r.Length == 0))
            {
                return new List<Posetilac>();
            }

            if (reci.Length == 1)
            {
                return svi.Where(p =>
                    Sadrzi(p.Prezime, reci[0])).ToList();
            }

            if (reci.Length == 2)
            {
                return svi.Where(p =>
                    Sadrzi(p.Prezime, reci[0]) &&
                    Sadrzi(p.Ime, reci[1])).ToList();
            }

            return svi.Where(p =>
                Sadrzi(p.BrojClanskeKarte, reci[0]) &&
                Sadrzi(p.Ime, reci[1]) &&
                Sadrzi(p.Prezime, reci[2])).ToList();
        }

        private bool Sadrzi(string? vrednost, string trazeno)
        {
            return vrednost != null &&
                vrednost.IndexOf(
                    trazeno,
                    StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // OBSERVER

        public void Subscribe(IObserver observer)
        {
            posetilacService.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            posetilacService.Unsubscribe(observer);
        }
    }
}