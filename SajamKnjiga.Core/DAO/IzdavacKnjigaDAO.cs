using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Storage;

namespace SajamKnjiga.Core.DAO
{
    public class IzdavacKnjigaDAO
    {
        private readonly Storage<IzdavacKnjiga> _storage;
        private readonly List<IzdavacKnjiga> _veze;

        public IzdavacKnjigaDAO()
        {
            _storage = new Storage<IzdavacKnjiga>("izdavac_knjiga.txt");
            _veze = _storage.Load();
        }

        public List<IzdavacKnjiga> GetAll() => _veze;

        public List<int> GetKnjigaIdsByIzdavac(int izdavacId)
            => _veze.Where(v => v.IzdavacId == izdavacId).Select(v => v.KnjigaId).Distinct().ToList();

        public void Add(int izdavacId, int knjigaId)
        {
            if (_veze.Any(v => v.IzdavacId == izdavacId && v.KnjigaId == knjigaId))
                return;

            _veze.Add(new IzdavacKnjiga(izdavacId, knjigaId));
            _storage.Save(_veze);
        }

        public void RemoveAllByIzdavac(int izdavacId)
        {
            if (_veze.RemoveAll(v => v.IzdavacId == izdavacId) > 0)
                _storage.Save(_veze);
        }
    }
}