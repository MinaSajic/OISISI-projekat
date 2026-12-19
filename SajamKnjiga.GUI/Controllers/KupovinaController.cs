using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.GUI.Controllers
{
    // Referenca: MVCExample, Controller/VehicleController.cs
    public class KupovinaController
    {
        private readonly KupovinaService kupovinaService;

        public KupovinaController(PovezivanjeEntiteta povezivanje)
        {
            kupovinaService = povezivanje.KupovineServis;
        }

        public List<Kupovina> DobaviSveKupovine()
        {
            return kupovinaService.DobaviSveKupovine();
        }

        public Kupovina DobaviKupovinu(string brojClanskeKarte, string isbn)
        {
            return kupovinaService.DobaviKupovinu(
                brojClanskeKarte, isbn);
        }

        public bool DodajKupovinu(Kupovina kupovina)
        {
            return kupovinaService.DodavanjeKupovine(kupovina);
        }

        public bool IzmeniKupovinu(Kupovina kupovina)
        {
            return kupovinaService.IzmenaKupovine(kupovina);
        }

        public void Subscribe(IObserver observer)
        {
            kupovinaService.Subscribe(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            kupovinaService.Unsubscribe(observer);
        }
    }
}