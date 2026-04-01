using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AsztalfoglalasWpf.Models;
using AsztalfoglalasWpf.Services;

namespace AsztalfoglalasWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DataService _data = new();
        private Map _currentMap;
        private TableModel _selectedTable;

        public MainWindow()
        {
            InitializeComponent();
            LoadMaps();

            btnSave.Click += BtnSave_Click;
            btnDelete.Click += BtnDelete_Click;
        }


        private void LoadMaps()
        {
            cmbMaps.ItemsSource = _data.Maps;
            cmbMaps.DisplayMemberPath = "Name";
            cmbMaps.SelectionChanged += (s, e) => DrawMap();

            if (_data.Maps.Count > 0)
                cmbMaps.SelectedIndex = 0;
        }

        private void DrawMap()
        {
            MapCanvas.Children.Clear();

            _currentMap = (Map)cmbMaps.SelectedItem;
            if (_currentMap == null) return;

            foreach (var table in _currentMap.Tables)
            {
                var btn = new Button
                {
                    Content = table.Name,
                    Width = 80,
                    Height = 50,
                    Tag = table
                };

                Canvas.SetLeft(btn, table.X);
                Canvas.SetTop(btn, table.Y);

                btn.Click += Table_Click;

                var res = _data.GetReservationForTable(table.Id);
                if (res != null)
                {
                    btn.Background = Brushes.LightGreen;
                    btn.Content = $"{table.Name}\n{res.CustomerName}\n{res.People} fő";
                }

                MapCanvas.Children.Add(btn);
            }
        }
        private void Table_Click(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            _selectedTable = (TableModel)btn.Tag;

            var res = _data.GetReservationForTable(_selectedTable.Id);

            txtName.Text = res?.CustomerName ?? "";
            txtPeople.Text = res?.People.ToString() ?? "1";

            if (res != null)
            {
                dpDate.SelectedDate = res.Time.Date;
                txtTime.Text = res.Time.ToString("HH:mm");
            }
            else
            {
                dpDate.SelectedDate = DateTime.Today;
                txtTime.Text = "19:00";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTable == null)
            {
                MessageBox.Show("Válassz ki egy asztalt.");
                return;
            }

            if (!int.TryParse(txtPeople.Text, out int people))
            {
                MessageBox.Show("Hibás létszám.");
                return;
            }

            DateTime time = DateTime.Parse($"{dpDate.SelectedDate:yyyy-MM-dd} {txtTime.Text}");

            var res = _data.GetReservationForTable(_selectedTable.Id)
                      ?? new Reservation { TableId = _selectedTable.Id };

            res.CustomerName = txtName.Text;
            res.People = people;
            res.Time = time;

            _data.SaveReservation(res);

            MessageBox.Show("Foglalás mentve.");
            DrawMap();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTable == null)
            {
                MessageBox.Show("Válassz ki egy asztalt.");
                return;
            }

            _data.DeleteReservation(_selectedTable.Id);

            txtName.Text = "";
            txtPeople.Text = "1";
            dpDate.SelectedDate = DateTime.Today;
            txtTime.Text = "19:00";

            MessageBox.Show("Foglalás törölve.");
            DrawMap();
        }
    }
}
