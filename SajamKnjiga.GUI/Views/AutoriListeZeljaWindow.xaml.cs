using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Localization;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SajamKnjiga.GUI.Views
{
    public partial class AutoriListeZeljaWindow : Window, INotifyPropertyChanged
    {
        private readonly List<Autor> _sviAutoriPosjetioca;
        private readonly string _nazivPosjetioca;
        private readonly PropertyChangedEventHandler _jezikPromijenjenHandler;

        public ObservableCollection<Autor> PrikazaniAutori { get; } = new();

        private string _tekstPretrage = string.Empty;
        public string TekstPretrage
        {
            get => _tekstPretrage;
            set
            {
                if (_tekstPretrage == value) return;
                _tekstPretrage = value;
                OnPropertyChanged();
            }
        }

        public AutoriListeZeljaWindow(string nazivPosjetioca, IEnumerable<Autor> autori)
        {
            InitializeComponent();

            _nazivPosjetioca = nazivPosjetioca;
            _sviAutoriPosjetioca = autori
                .GroupBy(a => a.Id)
                .Select(g => g.First())
                .ToList();

            DataContext = this;

            _jezikPromijenjenHandler = (_, _) => AzurirajNaslov();
            TranslationSource.Instance.PropertyChanged += _jezikPromijenjenHandler;
            Closed += (_, _) => TranslationSource.Instance.PropertyChanged -= _jezikPromijenjenHandler;

            AzurirajNaslov();
            PrimijeniPretragu();
        }

        private void AzurirajNaslov()
        {
            string baza = TranslationSource.Instance["WishlistAuthorsTitle"];
            Title = string.IsNullOrWhiteSpace(_nazivPosjetioca)
                ? baza
                : $"{baza} - {_nazivPosjetioca}";
        }

        private void PrimijeniPretragu()
        {
            string upit = (TekstPretrage ?? string.Empty).Trim();

            IEnumerable<Autor> filtrirani = string.IsNullOrEmpty(upit)
                ? _sviAutoriPosjetioca
                : _sviAutoriPosjetioca.Where(a =>
                    (a.Ime?.Contains(upit, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (a.Prezime?.Contains(upit, StringComparison.CurrentCultureIgnoreCase) ?? false) ||
                    (a.Email?.Contains(upit, StringComparison.CurrentCultureIgnoreCase) ?? false));

            PrikazaniAutori.Clear();
            foreach (var autor in filtrirani)
            {
                PrikazaniAutori.Add(autor);
            }
        }

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            PoljePretrage.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
            PrimijeniPretragu();
        }

        private void Ponisti_Click(object sender, RoutedEventArgs e)
        {
            TekstPretrage = string.Empty;
            PoljePretrage.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
            PrimijeniPretragu();
        }

        private void PoljePretrage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PoljePretrage.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
                PrimijeniPretragu();
            }
            else if (e.Key == Key.Escape)
            {
                TekstPretrage = string.Empty;
                PoljePretrage.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
                PrimijeniPretragu();
            }
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e) => Close();

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}