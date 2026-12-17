//Napravljeno po uzoru na vježbe: Termin 7 - MVC, primjer CRUDExample (Controller/VechilesController.cs)
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using System;
using System.Collections.Generic;
using System.Text;

namespace SajamKnjiga.Core.Controllers
{
    public class AutorController
    {
        private readonly AutorDAO _autorDAO;

        public AutorController()
        {
            _autorDAO = new AutorDAO();
        }

        public List<Autor> GetAllAutori()
        {
            return _autorDAO.GetAllAutori();
        }

        public void Add(Autor autor)
        {
            _autorDAO.AddAutor(autor);
        }

        public void Update(Autor autor)
        {
            _autorDAO.UpdateAutor(autor);
        }

        public void Delete(int autorId)
        {
            _autorDAO.RemoveAutor(autorId);
        }

        public void Subscribe(IObserver observer)
        {
            _autorDAO.AutorSubject.Subscribe(observer);
        }
    }
}
