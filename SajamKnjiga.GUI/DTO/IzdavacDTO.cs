using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class IzdavacDTO : INotifyPropertyChanged
    {
        private int _id;
        private int _sifra;
        private string _naziv = string.Empty;
        private int _sefIzdavacaId;
        private string _sefPrikaz = string.Empty;

        public Izdavac Model { get; }

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public int Sifra
        {
            get => _sifra;
            set { _sifra = value; OnPropertyChanged(); }
        }

        public string Naziv
        {
            get => _naziv;
            set { _naziv = value; OnPropertyChanged(); }
        }

        public int SefIzdavacaId
        {
            get => _sefIzdavacaId;
            set { _sefIzdavacaId = value; OnPropertyChanged(); }
        }

        public string SefPrikaz
        {
            get => _sefPrikaz;
            set { _sefPrikaz = value; OnPropertyChanged(); }
        }

        public IzdavacDTO()
        {
            Model = new Izdavac();
        }

        public IzdavacDTO(Izdavac izdavac, IEnumerable<Autor>? autori = null)
        {
            Model = izdavac;
            Id = izdavac.Id;
            Sifra = izdavac.Sifra;
            Naziv = izdavac.Naziv ?? string.Empty;
            SefIzdavacaId = izdavac.SefIzdavacaId;

            if (izdavac.SefIzdavaca != null)
            {
                SefPrikaz = $"{izdavac.SefIzdavaca.Ime} {izdavac.SefIzdavaca.Prezime}".Trim();
            }
            else if (autori != null)
            {
                var sef = autori.FirstOrDefault(a => a.Id == izdavac.SefIzdavacaId);
                SefPrikaz = sef != null ? $"{sef.Ime} {sef.Prezime}".Trim() : string.Empty;
            }
        }

        public Izdavac ToIzdavac()
        {
            Model.Id = Id;
            Model.Sifra = Sifra;
            Model.Naziv = Naziv.Trim();
            Model.SefIzdavacaId = SefIzdavacaId;
            return Model;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}