using System.Collections.Generic;
using System.Linq;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Storage;

namespace SajamKnjiga.Core.DAO
{
    public class PosjetilacZeljaDAO
    {
        private readonly Storage<PosjetilacZelja> _storage;
        private readonly List<PosjetilacZelja> _veze;
        public Subject ZeljeSubject { get; } = new();

        public PosjetilacZeljaDAO(string fileName = "zelje.txt")
        {
            _storage = new Storage<PosjetilacZelja>(fileName);
            _veze = _storage.Load();
        }

        public List<int> GetKnjigaIdsByPosjetilac(int posjetilacId)
        {
            return _veze
                .Where(v => v.PosjetilacId == posjetilacId)
                .Select(v => v.KnjigaId)
                .Distinct()
                .ToList();
        }

        public bool AddZelja(int posjetilacId, int knjigaId)
        {
            if (posjetilacId < 0 || knjigaId < 0)
                return false;

            if (_veze.Any(v => v.PosjetilacId == posjetilacId && v.KnjigaId == knjigaId))
                return false;

            _veze.Add(new PosjetilacZelja(posjetilacId, knjigaId));
            _storage.Save(_veze);
            ZeljeSubject.NotifyObservers();
            return true;
        }

        public bool RemoveZelja(int posjetilacId, int knjigaId)
        {
            int uklonjeno = _veze.RemoveAll(v => v.PosjetilacId == posjetilacId && v.KnjigaId == knjigaId);
            if (uklonjeno == 0)
                return false;

            _storage.Save(_veze);
            ZeljeSubject.NotifyObservers();
            return true;
        }

        public void Reload()
        {
            _veze.Clear();
            _veze.AddRange(_storage.Load());
            ZeljeSubject.NotifyObservers();
        }
    }
}