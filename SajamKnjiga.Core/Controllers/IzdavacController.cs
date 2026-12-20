using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controllers
{
    public class IzdavacController : Subject
    {
        private readonly IzdavacDAO _izdavacDao = new();
        private readonly IzdavacKnjigaDAO _vezeDao = new();

        public List<Izdavac> GetAllIzdavaci()
        {
            return _izdavacDao.GetAllIzdavaci();
        }

        public Izdavac Add(Izdavac izdavac)
        {
            var kreiran = _izdavacDao.AddIzdavac(izdavac);
            NotifyObservers();
            return kreiran;
        }

        public Izdavac? Update(Izdavac izdavac)
        {
            var azuriran = _izdavacDao.UpdateIzdavac(izdavac);
            NotifyObservers();
            return azuriran;
        }

        public Izdavac? Delete(int id)
        {
            var obrisan = _izdavacDao.RemoveIzdavac(id);
            NotifyObservers();
            return obrisan;
        }

        public List<Knjiga> GetKnjigeIzdavaca(Izdavac izdavac, IEnumerable<Knjiga> sveKnjige)
        {
            var knjigeList = sveKnjige.ToList();
            var ids = _vezeDao.GetKnjigaIdsByIzdavac(izdavac.Id).ToHashSet();

            if (izdavac.SpisakKnjiga is { Count: > 0 })
            {
                foreach (var k in izdavac.SpisakKnjiga)
                    ids.Add(k.Id);
            }

            return knjigeList.Where(k => ids.Contains(k.Id)).ToList();
        }
    }
}