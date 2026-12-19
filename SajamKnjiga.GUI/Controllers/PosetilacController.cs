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

        public PosetilacController(PovezivanjeEntiteta povezivanje)
        {
            posetilacService = povezivanje.PosetiociServis;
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