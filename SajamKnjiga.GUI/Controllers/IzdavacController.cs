using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.GUI.Controllers
{
    // Referenca: MVCExample, Controller/VehicleController.cs
    public class IzdavacController
    {
        private readonly IzdavacService izdavacService;
        private readonly AutorService autorService;
        private readonly KnjigaService knjigaService;

        public IzdavacController(PovezivanjeEntiteta povezivanje)
        {
            izdavacService = povezivanje.IzdavaciServis;
            autorService = povezivanje.AutoriServis;
            knjigaService = povezivanje.KnjigeServis;
        }

        public List<Izdavac> DobaviSveIzdavace()
        {
            return izdavacService.DobaviSveIzdavace();
        }

        public Izdavac DobaviIzdavaca(int sifra)
        {
            return izdavacService.DobaviIzdavaca(sifra);
        }

        public bool PostojiLiIzdavac(int sifra)
        {
            return izdavacService.PostojiLiIzdavac(sifra);
        }

        public List<Autor> DobaviKandidateZaSefa()
        {
            return autorService.DobaviSveAutore()
                .Where(a => a.GodineIskustva >= 5)
                .ToList();
        }

        public void DodajIzdavaca(Izdavac izdavac)
        {
            izdavacService.DodajIzdavaca(izdavac);
        }

        public void IzmeniIzdavaca(Izdavac izdavac)
        {
            izdavacService.IzmeniIzdavaca(izdavac);
        }

        public bool ImaPovezaneKnjige(int sifra)
        {
            return knjigaService.DobaviSveKnjige()
                .Any(k => k.SifraIzdavaca == sifra);
        }

        public bool ObrisiIzdavaca(int sifra)
        {
            if (!izdavacService.PostojiLiIzdavac(sifra))
            {
                return false;
            }

            if (ImaPovezaneKnjige(sifra))
            {
                return false;
            }

            izdavacService.ObrisiIzdavaca(sifra);

            return true;
        }

        public void Subscribe(IObserver observer)
        {
            izdavacService.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            izdavacService.Unsubscribe(observer);
        }
    }
}