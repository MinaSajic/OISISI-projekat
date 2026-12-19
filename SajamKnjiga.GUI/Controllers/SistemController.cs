using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.GUI.Controllers
{
    public class SistemController
    {
        private readonly CuvanjeSistemaService cuvanjeSistemaService;

        public SistemController(PovezivanjeEntiteta povezivanje)
        {
            cuvanjeSistemaService =
                new CuvanjeSistemaService(povezivanje);
        }

        public void SacuvajSve()
        {
            cuvanjeSistemaService.SacuvajSve();
        }
    }
}