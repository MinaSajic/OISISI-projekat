using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.GUI.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaService knjigaService;

        public KnjigaController(PovezivanjeEntiteta povezivanje)
        {
            knjigaService = povezivanje.KnjigeServis;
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
    }
}