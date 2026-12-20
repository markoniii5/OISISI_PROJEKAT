//Napravljeno po uzoru na vježbe: Termin 7 - MVC, primjer CRUDExample (Controller/VechilesController.cs)

using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Core.Controllers
{
    public class KnjigaController
    {
        private readonly KnjigaDAO _knjigaDAO;

        public KnjigaController()
        {
            _knjigaDAO = new KnjigaDAO();
        }

        public List<Knjiga> GetAllKnjige()
        {
            return _knjigaDAO.GetAllKnjige();
        }

        public void Add(Knjiga knjiga)
        {
            _knjigaDAO.AddKnjiga(knjiga);
        }

        public void Update(Knjiga knjiga)
        {
            _knjigaDAO.UpdateKnjiga(knjiga);
        }

        public void Delete(int knjigaId)
        {
            _knjigaDAO.RemoveKnjiga(knjigaId);
        }

        public void Subscribe(IObserver observer)
        {
            _knjigaDAO.KnjigaSubject.Subscribe(observer);
        }

        public bool HasDependencies(int knjigaId)
        {
            return _knjigaDAO.ImaZavisnosti(knjigaId);
        }

        public List<Knjiga> SearchKnjige(string upit)
        {
            var sveKnjige = _knjigaDAO.GetAllKnjige();

            if (string.IsNullOrWhiteSpace(upit))
                return sveKnjige;

            string pojam = upit.Trim();

            return sveKnjige.Where(k => k.Naziv.Contains(pojam, StringComparison.OrdinalIgnoreCase) ||
                            k.Isbn.Contains(pojam, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}