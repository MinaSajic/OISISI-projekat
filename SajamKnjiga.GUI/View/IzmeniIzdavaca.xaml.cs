using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class IzmeniIzdavaca : Window
    {
        public IzdavacDTO Izdavac { get; set; }

        public List<KeyValuePair<string, string>> Sefovi
        {
            get;
            set;
        }

        private readonly IzdavacController izdavacController;
        private readonly List<Autor> kandidati;

        public IzmeniIzdavaca(
            IzdavacController izdavacController,
            Izdavac izdavac)
        {
            InitializeComponent();

            this.izdavacController = izdavacController;

            Izdavac = new IzdavacDTO(izdavac);

            kandidati = izdavacController.DobaviKandidateZaSefa();

            Sefovi = kandidati.Select(a =>
                new KeyValuePair<string, string>(
                    a.LK,
                    a.Ime + " " + a.Prezime))
                .ToList();

            DataContext = this;

            Izdavac.PropertyChanged += Izdavac_PropertyChanged;

            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private void Izdavac_PropertyChanged(
            object? sender, PropertyChangedEventArgs e)
        {
            PotvrdiDugme.IsEnabled = ValidanUnos();
        }

        private bool ValidanUnos()
        {
            return Izdavac.Sifra > 0
                && !string.IsNullOrWhiteSpace(Izdavac.Naziv)
                && !Izdavac.Naziv.Contains('|')
                && !Izdavac.Naziv.Contains('\n')
                && !Izdavac.Naziv.Contains('\r')
                && kandidati.Any(a => a.LK == Izdavac.LkSefa);
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidanUnos())
            {
                return;
            }

            if (!izdavacController.PostojiLiIzdavac(Izdavac.Sifra))
            {
                MessageBox.Show("Izdavač nije pronađen.");
                return;
            }

            Autor sef = kandidati.First(
                a => a.LK == Izdavac.LkSefa);

            izdavacController.IzmeniIzdavaca(
                Izdavac.ToIzdavac(sef));

            DialogResult = true;
        }
    }
}