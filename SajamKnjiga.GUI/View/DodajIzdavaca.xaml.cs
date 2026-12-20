using System;
using System.Linq;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    public partial class DodajIzdavaca : Window
    {
        public IzdavacDTO Izdavac { get; set; }

        private readonly IzdavacController izdavacController;

        public DodajIzdavaca(IzdavacController izdavacController)
        {
            InitializeComponent();

            this.izdavacController = izdavacController;

            Izdavac = new IzdavacDTO();

            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(SifraTextBox.Text, out int sifra)
                || sifra <= 0
                || string.IsNullOrWhiteSpace(Izdavac.Naziv)
                || string.IsNullOrWhiteSpace(Izdavac.LkSefa))
            {
                MessageBox.Show("Neispravan unos podataka.");
                return;
            }

            Izdavac.Sifra = sifra;

            if (izdavacController.PostojiLiIzdavac(Izdavac.Sifra))
            {
                MessageBox.Show("Izdavač sa tom šifrom već postoji.");
                return;
            }

            Autor? sef = izdavacController.DobaviKandidateZaSefa()
                .FirstOrDefault(a => a.LK == Izdavac.LkSefa);

            if (sef == null)
            {
                MessageBox.Show(
                    "Šef mora biti postojeći autor sa najmanje 5 godina iskustva.");

                return;
            }

            try
            {
                Izdavac izdavac = Izdavac.ToIzdavac(sef);

                izdavacController.DodajIzdavaca(izdavac);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}