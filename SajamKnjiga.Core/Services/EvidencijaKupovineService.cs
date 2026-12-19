using System;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Services
{
    public class EvidencijaKupovineService
    {
        private readonly PovezivanjeEntiteta povezivanje;

        public EvidencijaKupovineService(PovezivanjeEntiteta povezivanje)
        {
            this.povezivanje = povezivanje;
        }

        public bool EvidentirajKupovinu(Kupovina kupovina)
        {
            string brojKarte =
                kupovina.Posetilac.BrojClanskeKarte;

            string isbn = kupovina.Knjiga.ISBN;

            Posetilac posetilac =
                povezivanje.PosetiociServis.DobaviPosetioca(brojKarte);

            Knjiga knjiga =
                povezivanje.KnjigeServis.DobaviKnjigu(isbn);

            // Provera postojanja posetioca i knjige

            if (posetilac == null || knjiga == null)
            {
                return false;
            }

            // Provera da li je knjiga na listi zelja

            if (!posetilac.IsbnKnjigaNaListiZelja.Contains(isbn))
            {
                return false;
            }

            // Provera da li kupovina vec postoji

            if (povezivanje.KupovineServis.PostojiLiKupovina(
                brojKarte, isbn))
            {
                return false;
            }

            // Provera ocene i datuma

            if (kupovina.Ocena < 1 || kupovina.Ocena > 5)
            {
                return false;
            }

            if (kupovina.DatumKupovine >
                DateOnly.FromDateTime(DateTime.Today))
            {
                return false;
            }

            if (kupovina.Komentar == null ||
                kupovina.Komentar.Contains('|') ||
                kupovina.Komentar.Contains('\n') ||
                kupovina.Komentar.Contains('\r'))
            {
                return false;
            }

            // Povezivanje sa postojecim objektima

            kupovina.Posetilac = posetilac;
            kupovina.Knjiga = knjiga;

            // Evidentiranje kupovine

            if (!povezivanje.KupovineServis.DodavanjeKupovine(kupovina))
            {
                return false;
            }

            // Dodavanje kupovine posetiocu

            posetilac.Kupovine.Add(kupovina);

            // Uklanjanje knjige sa liste zelja

            posetilac.ListaZelja.RemoveAll(
                k => k.ISBN == isbn);

            posetilac.IsbnKnjigaNaListiZelja.RemoveAll(
                k => k == isbn);

            knjiga.PosetiociListaZelja.RemoveAll(
                p => p == brojKarte);

            // Dodavanje reference na posetioca

            if (!knjiga.PosetiociKojiSuKupili.Contains(brojKarte))
            {
                knjiga.PosetiociKojiSuKupili.Add(brojKarte);
            }

            // Racunanje prosecne ocene

            posetilac.ProsecnaOcenaRecenzija =
                posetilac.Kupovine.Average(k => k.Ocena);

            // Cuvanje izmenjenih podataka posetioca

            povezivanje.PosetiociServis.IzmeniPosetioca(posetilac);

            return true;
        }
    }
}