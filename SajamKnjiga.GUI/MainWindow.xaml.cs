using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.GUI.Controllers;
using SajamKnjiga.GUI.DTO;
using SajamKnjiga.GUI.View;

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

        private readonly PovezivanjeEntiteta povezivanje;
        private readonly PosetilacController posetilacController;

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

            posetilacController.Subscribe(this);

            Update();

            // STATUS BAR

            timer = new DispatcherTimer();

            timer.Interval = TimeSpan.FromSeconds(1);

            timer.Tick += Timer_Tick;

            OsveziDatumIVreme();

            timer.Start();
        }

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedIndex == 0)
            {
                DodajPosetioca prozor =
                    new DodajPosetioca(posetilacController);

                prozor.Owner = this;

                prozor.ShowDialog();
            }
            else
            {
                MessageBox.Show("Dodavanje za ovaj tab još nije implementirano.");
            }
        }

        // OBSERVER

        public void Update()
        {
            Posetioci.Clear();

            foreach (Posetilac posetilac in
                     posetilacController.DobaviSvePosetioce())
            {
                Posetioci.Add(new PosetilacDTO(posetilac));
            }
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

        private void About_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sajam knjiga\n" +
                "Verzija 1.0\n\n" +
                "Informacioni sistem uprave sajma knjiga.\n\n" +
                "Autori:\n" +
                "Mina Sajić\n" +
                "Mia Buhmiler",
                "About");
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

            base.OnClosed(e);
        }
    }
}