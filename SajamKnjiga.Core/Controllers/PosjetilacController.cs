using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controllers
{
    public class PosjetilacController
    {
        private readonly PosjetilacDAO _posjetilacDAO;
        private readonly AdresaDAO _adresaDAO;
        private readonly KupovinaDAO _kupovinaDAO;
        private readonly AutorKnjigaDAO _autorKnjigaDAO;
        private readonly PosjetilacZeljaDAO _zeljeDao = new();

        public PosjetilacController()
        {
            _posjetilacDAO = new PosjetilacDAO();
            _adresaDAO = new AdresaDAO();
            _kupovinaDAO = new KupovinaDAO();
            _autorKnjigaDAO = new AutorKnjigaDAO();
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

        public List<Knjiga> GetZeljePosjetioca(
            int posjetilacId,
            IEnumerable<Knjiga> sveKnjige)
        {
            HashSet<int> ids = _zeljeDao
                .GetKnjigaIdsByPosjetilac(posjetilacId)
                .ToHashSet();

            return sveKnjige
                .Where(k => ids.Contains(k.Id))
                .ToList();
        }

        public List<Knjiga> GetKnjigeZaListuZelja(
            int posjetilacId,
            IEnumerable<Knjiga> sveKnjige)
        {
            HashSet<int> zeljene = _zeljeDao
                .GetKnjigaIdsByPosjetilac(posjetilacId)
                .ToHashSet();

            HashSet<int> kupljene = _kupovinaDAO.GetAllKupovine()
                .Where(k => k.PosjetilacId == posjetilacId)
                .Select(k => k.KnjigaId)
                .ToHashSet();

            return sveKnjige
                .Where(k => !zeljene.Contains(k.Id) &&
                            !kupljene.Contains(k.Id))
                .ToList();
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

        public List<Kupovina> GetKupovinePosjetioca(int posjetilacId)
        {
            return _kupovinaDAO.GetAllKupovine()
                .Where(k => k.PosjetilacId == posjetilacId)
                .ToList();
        }

        public List<Posjetilac> GetPosjetiociKojiZeleObjeKnjige(
    int prvaKnjigaId,
    int drugaKnjigaId,
    IEnumerable<Knjiga> sveKnjige)
        {
            return GetAllPosjetioci()
                .Where(posjetilac =>
                {
                    HashSet<int> zeljeneKnjige = GetZeljePosjetioca(
                            posjetilac.Id,
                            sveKnjige)
                        .Select(knjiga => knjiga.Id)
                        .ToHashSet();

                    return zeljeneKnjige.Contains(prvaKnjigaId) &&
                           zeljeneKnjige.Contains(drugaKnjigaId);
                })
                .ToList();
        }

        public List<Posjetilac> GetPosjetiociKojiSuKupiliPrvuAliNeDrugu(
            int prvaKnjigaId,
            int drugaKnjigaId)
        {
            return GetAllPosjetioci()
                .Where(posjetilac =>
                {
                    HashSet<int> kupljeneKnjige = GetKupovinePosjetioca(posjetilac.Id)
                        .Select(kupovina => kupovina.KnjigaId)
                        .ToHashSet();

                    return kupljeneKnjige.Contains(prvaKnjigaId) &&
                           !kupljeneKnjige.Contains(drugaKnjigaId);
                })
                .ToList();
        }


        public Kupovina AddKupovina(Kupovina kupovina)
        {
            return _kupovinaDAO.AddKupovina(kupovina);
        }

        public bool UkloniKupovinu(int kupovinaId)
        {
            return _kupovinaDAO.RemoveKupovina(kupovinaId) != null;
        }

        public List<Autor> GetAutoriIzListeZelja(
            int posjetilacId,
            IEnumerable<Knjiga> sveKnjige,
            IEnumerable<Autor> sviAutori)
        {
            List<Knjiga> zeljeKnjige =
                GetZeljePosjetioca(posjetilacId, sveKnjige);

            if (zeljeKnjige.Count == 0)
                return new List<Autor>();

            HashSet<int> autorIds = new();

            foreach (Knjiga knjiga in zeljeKnjige)
            {
                foreach (int autorId in
                         _autorKnjigaDAO.GetAllAutoreKnjige(knjiga.Id))
                {
                    autorIds.Add(autorId);
                }
            }

            return sviAutori
                .Where(a => autorIds.Contains(a.Id))
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .OrderBy(
                    a => a.Prezime,
                    System.StringComparer.CurrentCultureIgnoreCase)
                .ThenBy(
                    a => a.Ime,
                    System.StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
    }
}
