using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services
{
    public class ListaZeljaService
    {
        private readonly PovezivanjeEntiteta povezivanje;

        public ListaZeljaService(PovezivanjeEntiteta povezivanje)
        {
            this.povezivanje = povezivanje;
        }

        public List<Knjiga> DobaviDostupneKnjige(
            string brojClanskeKarte)
        {
            Posetilac posetilac =
                povezivanje.PosetiociServis.DobaviPosetioca(
                    brojClanskeKarte);

            if (posetilac == null)
            {
                return new List<Knjiga>();
            }

            return povezivanje.KnjigeServis.DobaviSveKnjige()
                .Where(k =>
                    !posetilac.IsbnKnjigaNaListiZelja.Contains(k.ISBN)

                    && !povezivanje.KupovineServis.PostojiLiKupovina(
                        brojClanskeKarte, k.ISBN))
                .ToList();
        }

        public bool DodajNaListuZelja(
            string brojClanskeKarte, string isbn)
        {
            Posetilac posetilac =
                povezivanje.PosetiociServis.DobaviPosetioca(
                    brojClanskeKarte);

            Knjiga knjiga =
                povezivanje.KnjigeServis.DobaviKnjigu(isbn);

            if (posetilac == null || knjiga == null)
            {
                return false;
            }

            if (povezivanje.KupovineServis.PostojiLiKupovina(
                brojClanskeKarte, isbn))
            {
                return false;
            }

            bool dodata = povezivanje.DodajKnjiguNaListuZelja(
                brojClanskeKarte, isbn);

            if (!dodata)
            {
                return false;
            }

            if (!knjiga.PosetiociListaZelja.Contains(brojClanskeKarte))
            {
                knjiga.PosetiociListaZelja.Add(brojClanskeKarte);
            }

            povezivanje.PosetiociServis.IzmeniPosetioca(posetilac);

            return true;
        }

        public bool UkloniSaListeZelja(
            string brojClanskeKarte, string isbn)
        {
            Posetilac posetilac =
                povezivanje.PosetiociServis.DobaviPosetioca(
                    brojClanskeKarte);

            Knjiga knjiga =
                povezivanje.KnjigeServis.DobaviKnjigu(isbn);

            if (posetilac == null || knjiga == null)
            {
                return false;
            }

            bool uklonjena = povezivanje.UkloniKnjiguSaListeZelja(
                brojClanskeKarte, isbn);

            if (!uklonjena)
            {
                return false;
            }

            knjiga.PosetiociListaZelja.RemoveAll(
                p => p == brojClanskeKarte);

            povezivanje.PosetiociServis.IzmeniPosetioca(posetilac);

            return true;
        }
    }
}