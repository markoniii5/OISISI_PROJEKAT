//Napravljeno po uzoru na vježbe: Termin 3 - Kolekcije i serijalizacija, primjer CRUDExample (DAO/VechilesDAO.cs)
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Storage;
using SajamKnjiga.Core.Observer;
using System.Linq;
namespace SajamKnjiga.Core.DAO;

public class KnjigaDAO
{
    private readonly List<Knjiga> _knjige;
    private readonly Storage<Knjiga> _storage;

    public Subject KnjigaSubject;
    public KnjigaDAO()
    {
        _storage = new Storage<Knjiga>("knjige.txt");
        _knjige = _storage.Load();
        KnjigaSubject = new Subject();
    }

    private int GenerateId()
    {
        if (_knjige.Count == 0) return 0;
        return _knjige[^1].Id + 1;
    }

    public Knjiga AddKnjiga(Knjiga knjiga)
    {
        knjiga.Id = GenerateId();
        _knjige.Add(knjiga);
        _storage.Save(_knjige);
        KnjigaSubject.NotifyObservers();
        return knjiga;
    }

    public Knjiga? UpdateKnjiga(Knjiga knjiga)
    {
        Knjiga? oldKnjiga = GetKnjigaById(knjiga.Id);
        if (oldKnjiga is null) return null;

        oldKnjiga.Isbn = knjiga.Isbn;
        oldKnjiga.Naziv = knjiga.Naziv;
        oldKnjiga.Zanr = knjiga.Zanr;
        oldKnjiga.GodinaIzdanja = knjiga.GodinaIzdanja;
        oldKnjiga.Cena = knjiga.Cena;
        oldKnjiga.BrojStrana = knjiga.BrojStrana;
        oldKnjiga.IzdavacId = knjiga.IzdavacId;

        _storage.Save(_knjige);
        KnjigaSubject.NotifyObservers();
        return oldKnjiga;
    }

    public Knjiga? RemoveKnjiga(int id)
    {
        Knjiga? knjiga = GetKnjigaById(id);
        if (knjiga == null) return null;

        _knjige.Remove(knjiga);
        _storage.Save(_knjige);
        KnjigaSubject.NotifyObservers();
        return knjiga;
    }

    private Knjiga? GetKnjigaById(int id)
    {
        return _knjige.Find(k => k.Id == id);
    }

    public List<Knjiga> GetAllKnjige()
    {
        return _knjige;
    }

    public bool ImaKnjigeAutora(int autorId)
    {
        return _knjige.Any(k => k.Autori.Any(a => a.Id == autorId));
    }

    public bool ImaZavisnosti(int knjigaId)
    {
        Knjiga? knjiga = GetKnjigaById(knjigaId);
        if (knjiga == null)
            return false;

        bool imaAutore = knjiga.Autori.Count > 0;
        bool imaKupce = knjiga.Kupci.Count > 0;
        bool imaListuZelja = knjiga.ListaZelja.Count > 0;

        return imaAutore || imaKupce || imaListuZelja;
    }
}
