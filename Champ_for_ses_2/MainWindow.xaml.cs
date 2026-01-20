using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Champ_for_ses_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadVM();
        }

        async public void LoadVM()
        {
            var httpClient = new HttpClient();
            var json = await httpClient.GetStringAsync(@"http://127.0.0.1:5005/api/vm");
            var newsList = JsonSerializer.Deserialize<List<Vm>>(json);

            TableVM.ItemsSource = newsList;
        }
    }
}