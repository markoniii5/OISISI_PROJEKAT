//Napravljeno po uzoru na vježbe: Termin 5 - WPF Binding, primjer CRUDExample (DTO/VechilesDTO.cs)
using System.ComponentModel;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class KnjigaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string isbn;
        public string Isbn
        {
            get { return isbn; }
            set
            {
                if (value != isbn)
                {
                    isbn = value;
                    OnPropertyChanged("Isbn");
                }
            }
        }

        private string naziv;
        public string Naziv
        {
            get { return naziv; }
            set
            {
                if (value != naziv)
                {
                    naziv = value;
                    OnPropertyChanged("Naziv");
                }
            }
        }

        private decimal cena;
        public decimal Cena
        {
            get { return cena; }
            set
            {
                if (value != cena)
                {
                    cena = value;
                    OnPropertyChanged("Cena");
                }
            }
        }

        private int godinaIzdanja;
        public int GodinaIzdanja
        {
            get { return godinaIzdanja; }
            set
            {
                if (value != godinaIzdanja)
                {
                    godinaIzdanja = value;
                    OnPropertyChanged("GodinaIzdanja");
                }
            }
        }

        private string zanr;
        public string Zanr
        {
            get { return zanr; }
            set
            {
                if (value != zanr)
                {
                    zanr = value;
                    OnPropertyChanged("Zanr");
                }
            }
        }

        public int BrojStrana { get; set; }
        public int IzdavacId { get; set; }

        public Knjiga ToKnjiga()
        {
            return new Knjiga(
                isbn,
                naziv,
                zanr,
                godinaIzdanja,
                cena,
                BrojStrana,
                IzdavacId
            )
            {
                Id = Id
            };
        }

        public KnjigaDTO()
        {
        }

        public KnjigaDTO(Knjiga k)
        {
            Id = k.Id;
            Isbn = k.Isbn;
            Naziv = k.Naziv;
            Cena = k.Cena;
            GodinaIzdanja = k.GodinaIzdanja;
            Zanr = k.Zanr;
            BrojStrana = k.BrojStrana;
            IzdavacId = k.IzdavacId;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}