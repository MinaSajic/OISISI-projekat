using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Storage;

namespace SajamKnjiga.Core.Services
{
    public class CuvanjeSistemaService
    {
        private readonly PovezivanjeEntiteta povezivanje;

        public CuvanjeSistemaService(PovezivanjeEntiteta povezivanje)
        {
            this.povezivanje = povezivanje;
        }

        public void SacuvajSve()
        {
            Storage<Posetilac> posetiociStorage =
                new Storage<Posetilac>("Posetioci.txt");

            posetiociStorage.Save(
                povezivanje.PosetiociServis.DobaviSvePosetioce());


            Storage<Autor> autoriStorage =
                new Storage<Autor>("Autori.txt");

            autoriStorage.Save(
                povezivanje.AutoriServis.DobaviSveAutore());


            Storage<Knjiga> knjigeStorage =
                new Storage<Knjiga>("Knjige.txt");

            knjigeStorage.Save(
                povezivanje.KnjigeServis.DobaviSveKnjige());


            Storage<Izdavac> izdavaciStorage =
                new Storage<Izdavac>("Izdavaci.txt");

            izdavaciStorage.Save(
                povezivanje.IzdavaciServis.DobaviSveIzdavace());


            Storage<Kupovina> kupovineStorage =
                new Storage<Kupovina>("Kupovine.txt");

            kupovineStorage.Save(
                povezivanje.KupovineServis.DobaviSveKupovine());
        }
    }
}