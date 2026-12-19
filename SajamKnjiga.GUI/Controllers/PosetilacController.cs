using System.Collections.Generic;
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