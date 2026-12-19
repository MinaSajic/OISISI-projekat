using System.Collections.Generic;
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

        public IzdavacController(PovezivanjeEntiteta povezivanje)
        {
            izdavacService = povezivanje.IzdavaciServis;
        }

        public List<Izdavac> DobaviSveIzdavace()
        {
            return izdavacService.DobaviSveIzdavace();
        }

        public Izdavac DobaviIzdavaca(int sifra)
        {
            return izdavacService.DobaviIzdavaca(sifra);
        }

        public void DodajIzdavaca(Izdavac izdavac)
        {
            izdavacService.DodajIzdavaca(izdavac);
        }

        public void IzmeniIzdavaca(Izdavac izdavac)
        {
            izdavacService.IzmeniIzdavaca(izdavac);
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