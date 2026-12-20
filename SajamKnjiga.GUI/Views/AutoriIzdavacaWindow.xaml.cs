using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.Localization;

namespace SajamKnjiga.GUI.Views
{
    public partial class AutoriIzdavacaWindow : Window, INotifyPropertyChanged
    {
        public sealed class AutorPrikazRow
        {
            public AutorDTO Autor { get; }
            public string Ime => Autor.Ime;
            public string Prezime => Autor.Prezime;
            public DateTime DatumRodjenja => Autor.DatumRodjenja;
            public string AdresaPrikaz { get; }
            public string Telefon => Autor.Telefon;
            public string Email => Autor.Email;

            public AutorPrikazRow(AutorDTO autor, string adresaPrikaz)
            {
                Autor = autor;
                AdresaPrikaz = adresaPrikaz;
            }
        }

        private readonly List<AutorPrikazRow> _sviAutori;
        private string _filterText = string.Empty;

        public ObservableCollection<AutorPrikazRow> PrikazaniAutori { get; } = new();

        public string FilterText
        {
            get => _filterText;
            set
            {
                if (_filterText == value) return;
                _filterText = value;
                OnPropertyChanged();
                PrimeniFilter();
            }
        }

        public AutoriIzdavacaWindow(
            string nazivIzdavaca,
            IEnumerable<Autor> autori,
            Func<int, string>? resolveAdresa = null)
        {
            InitializeComponent();

            Title = string.Format(TranslationSource.Instance["PublisherAuthorsTitle"], nazivIzdavaca);
            NaslovTextBlock.Text = Title;

            _sviAutori = autori.Select(a =>
            {
                var dto = new AutorDTO(a);
                var adresaTekst = resolveAdresa != null
                    ? resolveAdresa(dto.AdresaId)
                    : (dto.AdresaId > 0 ? $"ID: {dto.AdresaId}" : string.Empty);

                return new AutorPrikazRow(dto, adresaTekst);
            }).ToList();

            DataContext = this;
            PrimeniFilter();
        }

        private void PrimeniFilter()
        {
            var q = (FilterText ?? string.Empty).Trim();
            PrikazaniAutori.Clear();

            IEnumerable<AutorPrikazRow> filtrirani = string.IsNullOrEmpty(q)
                ? _sviAutori
                : _sviAutori.Where(r =>
                    (r.Ime?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Prezime?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Email?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.Telefon?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (r.AdresaPrikaz?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));

            foreach (var row in filtrirani)
                PrikazaniAutori.Add(row);
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}