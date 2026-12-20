// Napravljeno po uzoru na AutorDTO i vježbe: Termin 5 - WPF Binding.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.GUI.DTO
{
    public class PosjetilacDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _ime = string.Empty;
        public string Ime
        {
            get => _ime;
            set
            {
                if (_ime != value)
                {
                    _ime = value;
                    OnPropertyChanged(nameof(Ime));
                }
            }
        }

        private string _prezime = string.Empty;
        public string Prezime
        {
            get => _prezime;
            set
            {
                if (_prezime != value)
                {
                    _prezime = value;
                    OnPropertyChanged(nameof(Prezime));
                }
            }
        }

        private DateTime _datumRodjenja;
        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set
            {
                if (_datumRodjenja != value)
                {
                    _datumRodjenja = value;
                    OnPropertyChanged(nameof(DatumRodjenja));
                }
            }
        }

        private int _adresaId;
        public int AdresaId
        {
            get => _adresaId;
            set
            {
                if (_adresaId != value)
                {
                    _adresaId = value;
                    OnPropertyChanged(nameof(AdresaId));
                }
            }
        }

        private string _adresaTekst = string.Empty;
        public string AdresaTekst
        {
            get => _adresaTekst;
            set
            {
                if (_adresaTekst != value)
                {
                    _adresaTekst = value;
                    OnPropertyChanged(nameof(AdresaTekst));
                }
            }
        }

        public string AdresaPrikaz { get; set; } = string.Empty;

        private string _kontaktTelefon = string.Empty;
        public string KontaktTelefon
        {
            get => _kontaktTelefon;
            set
            {
                if (_kontaktTelefon != value)
                {
                    _kontaktTelefon = value;
                    OnPropertyChanged(nameof(KontaktTelefon));
                }
            }
        }

        private string _email = string.Empty;
        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged(nameof(Email));
                }
            }
        }

        private string _brojClanskeKarte = string.Empty;
        public string BrojClanskeKarte
        {
            get => _brojClanskeKarte;
            set
            {
                if (_brojClanskeKarte != value)
                {
                    _brojClanskeKarte = value;
                    OnPropertyChanged(nameof(BrojClanskeKarte));
                }
            }
        }

        private int _trenutnaGodinaClanstva;
        public int TrenutnaGodinaClanstva
        {
            get => _trenutnaGodinaClanstva;
            set
            {
                if (_trenutnaGodinaClanstva != value)
                {
                    _trenutnaGodinaClanstva = value;
                    OnPropertyChanged(nameof(TrenutnaGodinaClanstva));
                }
            }
        }

        private StatusPosjetioca _status = StatusPosjetioca.Redovan;
        public StatusPosjetioca Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        private double _prosecnaOcenaRecenzija;
        public double ProsecnaOcenaRecenzija
        {
            get => _prosecnaOcenaRecenzija;
            set
            {
                if (_prosecnaOcenaRecenzija != value)
                {
                    _prosecnaOcenaRecenzija = value;
                    OnPropertyChanged(nameof(ProsecnaOcenaRecenzija));
                }
            }
        }

        public PosjetilacDTO()
        {
        }

        public PosjetilacDTO(Posjetilac posjetilac)
        {
            Id = posjetilac.Id;
            Ime = posjetilac.Ime;
            Prezime = posjetilac.Prezime;
            DatumRodjenja = posjetilac.DatumRodjenja;
            AdresaId = posjetilac.AdresaId;
            KontaktTelefon = posjetilac.KontaktTelefon;
            Email = posjetilac.Email;
            BrojClanskeKarte = posjetilac.BrojClanskeKarte;
            TrenutnaGodinaClanstva = posjetilac.TrenutnaGodinaClanstva;
            Status = posjetilac.Status;
            ProsecnaOcenaRecenzija = posjetilac.ProsecnaOcenaRecenzija;
        }

        public Posjetilac ToPosjetilac(Adresa adresa)
        {
            return new Posjetilac(
                Ime,
                Prezime,
                DatumRodjenja,
                adresa,
                KontaktTelefon,
                Email,
                BrojClanskeKarte,
                TrenutnaGodinaClanstva,
                Status,
                ProsecnaOcenaRecenzija,
                new List<Kupovina>(),
                new List<Knjiga>())
            {
                Id = Id
            };
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}

