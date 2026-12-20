using System.Collections.Generic;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using System.Linq;

namespace SajamKnjiga.Core.Controllers
{
    public class PosjetilacController
    {
        private readonly PosjetilacDAO _posjetilacDAO;
        private readonly AdresaDAO _adresaDAO;
        private readonly KupovinaDAO _kupovinaDAO;

        private readonly PosjetilacZeljaDAO _zeljeDao = new();
        public PosjetilacController()
        {
            _posjetilacDAO = new PosjetilacDAO();
            _adresaDAO = new AdresaDAO();
            _kupovinaDAO = new KupovinaDAO();
        }

        public List<Posjetilac> GetAllPosjetioci()
        {
            return _posjetilacDAO.GetAllPosjetioci();
        }

        public List<Adresa> GetAllAdrese()
        {
            return _adresaDAO.GetAllAdrese();
        }
        public Adresa AddAdresa(Adresa adresa)
        {
            return _adresaDAO.AddAdresa(adresa);
        }

        public void Add(Posjetilac posjetilac)
        {
            _posjetilacDAO.AddPosjetilac(posjetilac);
        }

        public void Update(Posjetilac posjetilac)
        {
            _posjetilacDAO.UpdatePosjetilac(posjetilac);
        }

        public void Delete(int posjetilacId)
        {
            _posjetilacDAO.RemovePosjetilac(posjetilacId);
        }

        public bool HasRelatedPurchases(int posjetilacId)
        {
            return _kupovinaDAO.GetAllKupovine()
                .Exists(k => k.PosjetilacId == posjetilacId);
        }

        public void Subscribe(IObserver observer)
        {
            _posjetilacDAO.PosjetilacSubject.Subscribe(observer);
        }

        public List<Knjiga> GetZeljePosjetioca(int posjetilacId, IEnumerable<Knjiga> sveKnjige)
        {
            var ids = _zeljeDao.GetKnjigaIdsByPosjetilac(posjetilacId).ToHashSet();
            return sveKnjige.Where(k => ids.Contains(k.Id)).ToList();
        }

        public bool DodajKnjiguUListuZelja(int posjetilacId, int knjigaId)
        {
            return _zeljeDao.AddZelja(posjetilacId, knjigaId);
        }

        public bool UkloniKnjiguIzListeZelja(int posjetilacId, int knjigaId)
        {
            return _zeljeDao.RemoveZelja(posjetilacId, knjigaId);
        }

        public void OsvjeziZeljeIzFajla()
        {
            _zeljeDao.Reload();
        }
    }
}
