using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.GUI.Controllers
{
    public class AutorController
    {
        private readonly AutorService autorService;

        public AutorController(PovezivanjeEntiteta povezivanje)
        {
            autorService = povezivanje.AutoriServis;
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
            if (!autorService.PostojiLiAutor(lk))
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
    }
}