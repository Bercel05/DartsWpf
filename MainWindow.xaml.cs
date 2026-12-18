using System.Linq.Expressions;
using System.Net.Http;
using System.Net.Http.Json;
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
using static System.Net.WebRequestMethods;

namespace DartsWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public string url = "https://darts.sulla.hu/darts";
        public HttpClient client = new HttpClient();
        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }
        private async void LoadPlayers()
        {
            try
            {
                var data = await client.GetFromJsonAsync<List<Darts>>(url);
                dataGrid.ItemsSource = data;

            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void kijeloles(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts j = dataGrid.SelectedItem as Darts;
                    kep.Source = new BitmapImage(new Uri(j.image_url));
                    nev.Content = j.name;
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }
        }
        private async Task uj(object sender, RoutedEventArgs e)
        {
            try
            {

                Darts ujjatekos = new Darts(-1, "Márkus Bercel", "2005-07-09", 0, "https://images.gc.pdcservices.co.uk/fit-in/1600x1600/3d3c0da0-f81a-11f1-9e54-179ad53f8934.jpg", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQqqQP1_m_XV1wH12bzlNkQQESkOEYRSTh9gVN9mJNUKA&s=10");
                var r = await client.PostAsJsonAsync(url, ujjatekos);

            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private async Task torles(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.DeleteAsync(url + $"/{d.id}");
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                LoadPlayers();
            }
        }


            private async void modosit(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dataGrid.SelectedItem as Darts;
                    var r = await client.PutAsJsonAsync(url + $"/{d.id}", d);
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
                LoadPlayers();
            }
        }
    }
}
        

  



