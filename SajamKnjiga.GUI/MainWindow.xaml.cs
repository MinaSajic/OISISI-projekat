using System;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Threading;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.View;
using System.ComponentModel;
using System.Windows.Controls;
using System.Linq;

namespace SajamKnjiga.GUI
{
    // Referenca: MVCExample, GUI/MainWindow.xaml.cs
    public partial class MainWindow : Window, IObserver
    {
        public ObservableCollection<PosetilacDTO> Posetioci
        {
            get;
            set;
        } = new ObservableCollection<PosetilacDTO>();

        public PosetilacDTO? IzabraniPosetilac { get; set; }

        public ObservableCollection<AutorDTO> Autori
        {
            get;
            set;
        } = new ObservableCollection<AutorDTO>();

        public AutorDTO? IzabraniAutor { get; set; }

        public ObservableCollection<KnjigaDTO> Knjige
        {
            get;
            set;
        } = new ObservableCollection<KnjigaDTO>();

        public KnjigaDTO? IzabranaKnjiga { get; set; }

        private readonly PovezivanjeEntiteta povezivanje;
        private readonly PosetilacController posetilacController;
        private readonly AutorController autorController;
        private readonly KnjigaController knjigaController;

        private const int VelicinaStranice = 16;

        private int trenutnaStranaAutora = 1;
        private int trenutnaStranaKnjiga = 1;

        private List<AutorDTO> sviAutori = new List<AutorDTO>();
        private List<KnjigaDTO> sveKnjige = new List<KnjigaDTO>();

        private string poslednjaKolonaAutora = "";
        private string poslednjaKolonaKnjiga = "";

        private string upitPosetilaca = "";

        private ListSortDirection smerAutora =
            ListSortDirection.Ascending;

        private ListSortDirection smerKnjiga =
            ListSortDirection.Ascending;

        private readonly DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;

            DataContext = this;

            povezivanje = new PovezivanjeEntiteta();

            posetilacController =
                new PosetilacController(povezivanje);

            autorController =
                new AutorController(povezivanje);

            knjigaController =
                new KnjigaController(povezivanje);

            posetilacController.Subscribe(this);
            autorController.Subscribe(this);
            knjigaController.Subscribe(this);

            Update();

            // STATUS BAR

            timer = new DispatcherTimer();

            timer.Interval = TimeSpan.FromSeconds(1);

            timer.Tick += Timer_Tick;

            OsveziDatumIVreme();

            timer.Start();
        }

        // DODAVANJE

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedIndex == 0)
            {
                DodajPosetioca prozor =
                    new DodajPosetioca(posetilacController);

                prozor.Owner = this;

                prozor.ShowDialog();
            }
            else if (GlavniTabovi.SelectedIndex == 1)
            {
                DodajIzmeniAutora prozor =
                    new DodajIzmeniAutora(autorController);

                prozor.Owner = this;

                prozor.ShowDialog();
            }
            else if (GlavniTabovi.SelectedIndex == 2)
            {
                DodajIzmeniKnjigu prozor =
                    new DodajIzmeniKnjigu(knjigaController);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else
            {
                MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.");
            }
        }

        // IZMENA

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedIndex == 0)
            {
                if (IzabraniPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca za izmenu.");
                    return;
                }

                Posetilac posetilac =
                    posetilacController.DobaviPosetioca(
                        IzabraniPosetilac.BrojClanskeKarte);

                if (posetilac == null)
                {
                    MessageBox.Show("Posetilac nije pronađen.");
                    return;
                }

                IzmeniPosetioca prozor =
                    new IzmeniPosetioca(
                        posetilacController, posetilac);

                prozor.Owner = this;

                prozor.ShowDialog();
            }
            else if (GlavniTabovi.SelectedIndex == 1)
            {
                if (IzabraniAutor == null)
                {
                    MessageBox.Show("Izaberite autora za izmenu.");
                    return;
                }

                Autor autor =
                    autorController.DobaviAutora(IzabraniAutor.LK);

                if (autor == null)
                {
                    MessageBox.Show("Autor nije pronađen.");
                    return;
                }

                DodajIzmeniAutora prozor =
                    new DodajIzmeniAutora(autorController, autor);

                prozor.Owner = this;

                prozor.ShowDialog();
            }
            else if (GlavniTabovi.SelectedIndex == 2)
            {
                if (IzabranaKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu za izmenu.");
                    return;
                }

                Knjiga knjiga = knjigaController.DobaviKnjigu(IzabranaKnjiga.ISBN);

                if (knjiga == null)
                {
                    MessageBox.Show("Knjiga nije pronađena.");
                    return;
                }

                DodajIzmeniKnjigu prozor =
                    new DodajIzmeniKnjigu(knjigaController, knjiga);

                prozor.Owner = this;
                prozor.ShowDialog();
            }
            else
            {
                MessageBox.Show("Izmena za ovaj tab još nije implementirana.");
            }
        }

        // BRISANJE

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedIndex == 0)
            {
                if (IzabraniPosetilac == null)
                {
                    MessageBox.Show("Izaberite posetioca za brisanje.");
                    return;
                }

                MessageBoxResult rezultat = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete izabranog posetioca?",
                    "Brisanje posetioca",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (rezultat == MessageBoxResult.Yes)
                {
                    bool obrisan =
                        posetilacController.ObrisiPosetioca(
                            IzabraniPosetilac.BrojClanskeKarte);

                    if (!obrisan)
                    {
                        MessageBox.Show("Posetilac nije pronađen.");
                    }
                }
            }
            else if (GlavniTabovi.SelectedIndex == 1)
            {
                if (IzabraniAutor == null)
                {
                    MessageBox.Show("Izaberite autora za brisanje.");
                    return;
                }

                MessageBoxResult rezultat = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete izabranog autora?",
                    "Brisanje autora",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (rezultat == MessageBoxResult.Yes)
                {
                    bool obrisan =
                        autorController.ObrisiAutora(IzabraniAutor.LK);

                    if (!obrisan)
                    {
                        MessageBox.Show(
                            "Autor ne može biti obrisan. Proverite da li ima povezane knjige ili je šef izdavača.");
                    }
                }
            }
            else if (GlavniTabovi.SelectedIndex == 2)
            {
                if (IzabranaKnjiga == null)
                {
                    MessageBox.Show("Izaberite knjigu za brisanje.");
                    return;
                }

                MessageBoxResult rezultat = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete izabranu knjigu?",
                    "Brisanje knjige",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (rezultat == MessageBoxResult.Yes)
                {
                    bool obrisana =
                        knjigaController.ObrisiKnjigu(
                            IzabranaKnjiga.ISBN);

                    if (!obrisana)
                    {
                        MessageBox.Show(
                            "Knjiga ne može biti obrisana. Proverite da li je povezana sa autorima, izdavačem, kupovinom ili listom želja.");
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    "Brisanje za ovaj tab još nije implementirano.");
            }
        }

        // PRETRAGA POSETILACA

        private void OsveziPosetioce()
        {
            Posetioci.Clear();

            foreach (Posetilac posetilac in
                     posetilacController.PretraziPosetioce(
                         upitPosetilaca))
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }
        }

        // PRETRAGA ENTITETA

        private void Pretrazi_Click(object sender, RoutedEventArgs e)
        {
            string upit = PretragaTextBox.Text.Trim();

            if (GlavniTabovi.SelectedIndex == 0)
            {
                upitPosetilaca = upit;

                OsveziPosetioce();
            }
            else if (GlavniTabovi.SelectedIndex == 1)
            {
                sviAutori.Clear();

                foreach (Autor autor in
                         autorController.PretraziAutore(upit))
                {
                    sviAutori.Add(new AutorDTO(autor));
                }

                trenutnaStranaAutora = 1;

                PrikaziStranicuAutora();
            }
            else if (GlavniTabovi.SelectedIndex == 2)
            {
                sveKnjige.Clear();

                foreach (Knjiga knjiga in
                         knjigaController.PretraziKnjige(upit))
                {
                    sveKnjige.Add(new KnjigaDTO(knjiga));
                }

                trenutnaStranaKnjiga = 1;

                PrikaziStranicuKnjiga();
            }
        }

        // CUVANJE PODATAKA

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            SistemController sistemController =
                new SistemController(povezivanje);

            try
            {
                sistemController.SacuvajSve();

                MessageBox.Show(
                    "Podaci su uspešno sačuvani.",
                    "Save",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Greška prilikom čuvanja podataka:\n" + ex.Message,
                    "Greška",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // OTVARANJE IZDAVACA

        private void OtvoriIzdavace_Click(
            object sender, RoutedEventArgs e)
        {
            IzdavacController izdavacController =
                new IzdavacController(povezivanje);

            Izdavaci prozor =
                new Izdavaci(izdavacController);

            prozor.Owner = this;

            prozor.ShowDialog();
        }

        // PAGINACIJA AUTORA

        private void PrikaziStranicuAutora()
        {
            int ukupanBrojStranica = Math.Max(1,
                (sviAutori.Count + VelicinaStranice - 1)
                / VelicinaStranice);

            trenutnaStranaAutora = Math.Max(1,
                Math.Min(trenutnaStranaAutora, ukupanBrojStranica));

            Autori.Clear();

            int pocetak =
                (trenutnaStranaAutora - 1) * VelicinaStranice;

            int kraj =
                Math.Min(pocetak + VelicinaStranice, sviAutori.Count);

            for (int i = pocetak; i < kraj; i++)
            {
                Autori.Add(sviAutori[i]);
            }

            StranaAutor.Text =
                $"Strana {trenutnaStranaAutora} / {ukupanBrojStranica}";

            PrethodnaAutor.IsEnabled =
                trenutnaStranaAutora > 1;

            SledecaAutor.IsEnabled =
                trenutnaStranaAutora < ukupanBrojStranica;
        }

        // PAGINACIJA KNJIGA

        private void PrikaziStranicuKnjiga()
        {
            int ukupanBrojStranica = Math.Max(1,
                (sveKnjige.Count + VelicinaStranice - 1)
                / VelicinaStranice);

            trenutnaStranaKnjiga = Math.Max(1,
                Math.Min(trenutnaStranaKnjiga, ukupanBrojStranica));

            Knjige.Clear();

            int pocetak =
                (trenutnaStranaKnjiga - 1) * VelicinaStranice;

            int kraj =
                Math.Min(pocetak + VelicinaStranice, sveKnjige.Count);

            for (int i = pocetak; i < kraj; i++)
            {
                Knjige.Add(sveKnjige[i]);
            }

            StranaKnjiga.Text =
                $"Strana {trenutnaStranaKnjiga} / {ukupanBrojStranica}";

            PrethodnaKnjiga.IsEnabled =
                trenutnaStranaKnjiga > 1;

            SledecaKnjiga.IsEnabled =
                trenutnaStranaKnjiga < ukupanBrojStranica;
        }

        private void PrethodnaAutor_Click(
            object sender, RoutedEventArgs e)
        {
            trenutnaStranaAutora--;

            PrikaziStranicuAutora();
        }

        private void SledecaAutor_Click(
            object sender, RoutedEventArgs e)
        {
            trenutnaStranaAutora++;

            PrikaziStranicuAutora();
        }

        private void PrethodnaKnjiga_Click(
            object sender, RoutedEventArgs e)
        {
            trenutnaStranaKnjiga--;

            PrikaziStranicuKnjiga();
        }

        private void SledecaKnjiga_Click(
            object sender, RoutedEventArgs e)
        {
            trenutnaStranaKnjiga++;

            PrikaziStranicuKnjiga();
        }

        // SORTIRANJE AUTORA

        private void AutoriGrid_Sorting(
            object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string kolona = e.Column.SortMemberPath;

            if (poslednjaKolonaAutora == kolona)
            {
                smerAutora =
                    smerAutora == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                smerAutora = ListSortDirection.Ascending;
            }

            poslednjaKolonaAutora = kolona;

            bool rastuce =
                smerAutora == ListSortDirection.Ascending;

            sviAutori = kolona switch
            {
                "Ime" => rastuce
                    ? sviAutori.OrderBy(a => a.Ime).ToList()
                    : sviAutori.OrderByDescending(a => a.Ime).ToList(),

                "Prezime" => rastuce
                    ? sviAutori.OrderBy(a => a.Prezime).ToList()
                    : sviAutori.OrderByDescending(a => a.Prezime).ToList(),

                "LK" => rastuce
                    ? sviAutori.OrderBy(a => a.LK).ToList()
                    : sviAutori.OrderByDescending(a => a.LK).ToList(),

                "DatumRodjenja" => rastuce
                    ? sviAutori.OrderBy(a => a.DatumRodjenja).ToList()
                    : sviAutori.OrderByDescending(a => a.DatumRodjenja).ToList(),

                "Email" => rastuce
                    ? sviAutori.OrderBy(a => a.Email).ToList()
                    : sviAutori.OrderByDescending(a => a.Email).ToList(),

                _ => sviAutori
            };

            foreach (DataGridColumn c in AutoriGrid.Columns)
            {
                c.SortDirection = null;
            }

            e.Column.SortDirection = smerAutora;

            trenutnaStranaAutora = 1;

            PrikaziStranicuAutora();
        }

        // SORTIRANJE KNJIGA

        private void KnjigeGrid_Sorting(
            object sender, DataGridSortingEventArgs e)
        {
            e.Handled = true;

            string kolona = e.Column.SortMemberPath;

            if (poslednjaKolonaKnjiga == kolona)
            {
                smerKnjiga =
                    smerKnjiga == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            }
            else
            {
                smerKnjiga = ListSortDirection.Ascending;
            }

            poslednjaKolonaKnjiga = kolona;

            bool rastuce =
                smerKnjiga == ListSortDirection.Ascending;

            sveKnjige = kolona switch
            {
                "ISBN" => rastuce
                    ? sveKnjige.OrderBy(k => k.ISBN).ToList()
                    : sveKnjige.OrderByDescending(k => k.ISBN).ToList(),

                "Naziv" => rastuce
                    ? sveKnjige.OrderBy(k => k.Naziv).ToList()
                    : sveKnjige.OrderByDescending(k => k.Naziv).ToList(),

                "Cena" => rastuce
                    ? sveKnjige.OrderBy(k => k.Cena).ToList()
                    : sveKnjige.OrderByDescending(k => k.Cena).ToList(),

                "GodinaIzdanja" => rastuce
                    ? sveKnjige.OrderBy(k => k.GodinaIzdanja).ToList()
                    : sveKnjige.OrderByDescending(k => k.GodinaIzdanja).ToList(),

                "Zanr" => rastuce
                    ? sveKnjige.OrderBy(k => k.Zanr).ToList()
                    : sveKnjige.OrderByDescending(k => k.Zanr).ToList(),

                _ => sveKnjige
            };

            foreach (DataGridColumn c in KnjigeGrid.Columns)
            {
                c.SortDirection = null;
            }

            e.Column.SortDirection = smerKnjiga;

            trenutnaStranaKnjiga = 1;

            PrikaziStranicuKnjiga();
        }

        // OBSERVER

        public void Update()
        {
            // POSETIOCI

            OsveziPosetioce();

            // AUTORI

            sviAutori.Clear();

            foreach (Autor autor in
                     autorController.DobaviSveAutore())
            {
                sviAutori.Add(new AutorDTO(autor));
            }

            PrikaziStranicuAutora();

            // KNJIGE

            sveKnjige.Clear();

            foreach (Knjiga knjiga in
                     knjigaController.DobaviSveKnjige())
            {
                sveKnjige.Add(new KnjigaDTO(knjiga));
            }

            PrikaziStranicuKnjiga();
        }

        // MENU BAR

        private void OtvoriPosetioce_Click(
            object sender, RoutedEventArgs e)
        {
            GlavniTabovi.SelectedIndex = 0;
        }

        private void OtvoriAutore_Click(
            object sender, RoutedEventArgs e)
        {
            GlavniTabovi.SelectedIndex = 1;
        }

        private void OtvoriKnjige_Click(
            object sender, RoutedEventArgs e)
        {
            GlavniTabovi.SelectedIndex = 2;
        }

        private void Zatvori_Click(
            object sender, RoutedEventArgs e)
        {
            Close();
        }

        // ABOUT

        private void About_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sajam knjiga\n" +
                "Verzija 1.0\n\n" +

                "Opis aplikacije:\n" +
                "Informacioni sistem za upravljanje sajmom knjiga, " +
                "posetiocima, autorima, knjigama i izdavačima.\n\n" +

                "Autorke:\n\n" +

                "Mina Sajić\n" +
                "Studentkinja Fakulteta tehničkih nauka u Novom Sadu, " +
                "smer Računarstvo i automatika.\n\n" +

                "Mia Buhmiler\n" +
                "Studentkinja Fakulteta tehničkih nauka u Novom Sadu.",

                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // STATUS BAR

        private void Timer_Tick(object? sender, EventArgs e)
        {
            OsveziDatumIVreme();
        }

        private void OsveziDatumIVreme()
        {
            TrenutniDatum.Text =
                DateTime.Now.ToString("dd.MM.yyyy.");

            TrenutnoVreme.Text =
                DateTime.Now.ToString("HH:mm:ss");
        }

        // ZATVARANJE PROZORA

        protected override void OnClosed(EventArgs e)
        {
            timer.Stop();

            posetilacController.Unsubscribe(this);
            autorController.Unsubscribe(this);
            knjigaController.Unsubscribe(this);

            base.OnClosed(e);
        }
    }
}