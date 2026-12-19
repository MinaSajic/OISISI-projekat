using System;
using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;

namespace SajamKnjiga.GUI.View
{
    // Referenca: MVCExample, GUI/MainWindow.xaml.cs
    public partial class Izdavaci : Window, IObserver
    {
        public ObservableCollection<IzdavacDTO> ListaIzdavaca
        {
            get;
            set;
        } = new ObservableCollection<IzdavacDTO>();

        public IzdavacDTO? IzabraniIzdavac { get; set; }

        private readonly IzdavacController izdavacController;

        public Izdavaci(IzdavacController izdavacController)
        {
            InitializeComponent();

            this.izdavacController = izdavacController;

            DataContext = this;

            izdavacController.Subscribe(this);

            Update();
        }

        // OBSERVER

        public void Update()
        {
            ListaIzdavaca.Clear();

            foreach (Izdavac izdavac in
                     izdavacController.DobaviSveIzdavace())
            {
                ListaIzdavaca.Add(new IzdavacDTO(izdavac));
            }
        }

        // DODAVANJE IZDAVACA

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            DodajIzdavaca prozor =
                new DodajIzdavaca(izdavacController);

            prozor.Owner = this;

            prozor.ShowDialog();
        }

        // IZMENA IZDAVACA

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            if (IzabraniIzdavac == null)
            {
                MessageBox.Show("Izaberite izdavača za izmenu.");
                return;
            }

            Izdavac izdavac = izdavacController.DobaviIzdavaca(
                IzabraniIzdavac.Sifra);

            if (izdavac == null)
            {
                MessageBox.Show("Izdavač nije pronađen.");
                return;
            }

            IzmeniIzdavaca prozor =
                new IzmeniIzdavaca(izdavacController, izdavac);

            prozor.Owner = this;

            prozor.ShowDialog();
        }

        // BRISANJE IZDAVACA

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (IzabraniIzdavac == null)
            {
                MessageBox.Show("Izaberite izdavača za brisanje.");
                return;
            }

            int sifra = IzabraniIzdavac.Sifra;

            if (izdavacController.ImaPovezaneKnjige(sifra))
            {
                MessageBox.Show(
                    "Izdavač se ne može obrisati jer ima povezane knjige.",
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult rezultat = MessageBox.Show(
                "Da li ste sigurni da želite da obrišete izdavača?",
                "Brisanje izdavača",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (rezultat == MessageBoxResult.Yes)
            {
                bool obrisan =
                    izdavacController.ObrisiIzdavaca(sifra);

                if (!obrisan)
                {
                    MessageBox.Show("Brisanje nije uspelo.");
                }
            }
        }

        // ZATVARANJE PROZORA

        private void Zatvori_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            izdavacController.Unsubscribe(this);

            base.OnClosed(e);
        }
    }
}