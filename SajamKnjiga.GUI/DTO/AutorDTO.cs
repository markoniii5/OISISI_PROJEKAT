//Napravljeno po uzoru na vježbe: Termin 5 - WPF Binding, primjer CRUDExample (DTO/VechilesDTO.cs)
using System;
using System.ComponentModel;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class AutorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string ime;
        public string Ime
        {
            get { return ime; }
            set
            {
                if (value != ime)
                {
                    ime = value;
                    OnPropertyChanged("Ime");
                }
            }
        }

        private string prezime;
        public string Prezime
        {
            get { return prezime; }
            set
            {
                if (value != prezime)
                {
                    prezime = value;
                    OnPropertyChanged("Prezime");
                }
            }
        }

        private string brojLicneKarte;
        public string BrojLicneKarte
        {
            get { return brojLicneKarte; }
            set
            {
                if (value != brojLicneKarte)
                {
                    brojLicneKarte = value;
                    OnPropertyChanged("BrojLicneKarte");
                }
            }
        }

        private DateTime datumRodjenja;
        public DateTime DatumRodjenja
        {
            get { return datumRodjenja; }
            set
            {
                if (value != datumRodjenja)
                {
                    datumRodjenja = value;
                    OnPropertyChanged("DatumRodjenja");
                }
            }
        }

        private string email;
        public string Email
        {
            get { return email; }
            set
            {
                if (value != email)
                {
                    email = value;
                    OnPropertyChanged("Email");
                }
            }
        }

        public int AdresaId { get; set; }
        public string Telefon { get; set; }
        public int GodineIskustva { get; set; }

        public Autor ToAutor()
        {
            return new Autor(
                ime,
                prezime,
                datumRodjenja,
                AdresaId,
                Telefon,
                email,
                brojLicneKarte,
                GodineIskustva
            )
            {
                Id = Id
            };
        }

        public AutorDTO()
        {
        }

        public AutorDTO(Autor a)
        {
            Id = a.Id;
            Ime = a.Ime;
            Prezime = a.Prezime;
            BrojLicneKarte = a.BrojLicneKarte;
            DatumRodjenja = a.DatumRodjenja;
            Email = a.Email;
            AdresaId = a.AdresaId;
            Telefon = a.Telefon;
            GodineIskustva = a.GodineIskustva;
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
