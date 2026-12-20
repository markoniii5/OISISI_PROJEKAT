using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;

namespace SajamKnjiga.Core.Controllers
{
    public class IzdavacController : Subject
    {
        private readonly IzdavacDAO _izdavacDao = new();
        private readonly IzdavacKnjigaDAO _vezeDao = new();
        private readonly AutorKnjigaDAO _autorKnjigaDao = new();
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

        public List<Autor> GetAutoriIzdavaca(
             Izdavac izdavac,
             IEnumerable<Knjiga> sveKnjige,
             IEnumerable<Autor> sviAutori)
        {
            var autoriPoId = sviAutori.ToDictionary(a => a.Id);
            var rezultat = new Dictionary<int, Autor>();

            var knjigeIzdavaca = GetKnjigeIzdavaca(izdavac, sveKnjige);
            foreach (var knjiga in knjigeIzdavaca)
            {
                foreach (var autorId in _autorKnjigaDao.GetAllAutoreKnjige(knjiga.Id))
                {
                    if (autoriPoId.TryGetValue(autorId, out var autor))
                        rezultat[autor.Id] = autor;
                }
            }

            if (izdavac.SpisakAutora is { Count: > 0 })
            {
                foreach (var autor in izdavac.SpisakAutora)
                    rezultat[autor.Id] = autor;
            }

            if (izdavac.SefIzdavaca != null && izdavac.SefIzdavaca.Id > 0)
            {
                rezultat[izdavac.SefIzdavaca.Id] = izdavac.SefIzdavaca;
            }

            return rezultat.Values
                .OrderBy(a => a.Prezime)
                .ThenBy(a => a.Ime)
                .ToList();
        }
    }
}