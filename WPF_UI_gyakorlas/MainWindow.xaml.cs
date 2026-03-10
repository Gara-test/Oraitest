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

namespace WPF_UI_gyakorlas
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public class Uticel
        {
            public string UticelNev {  get; set; }
            public string Orszag { get; set; }
            public int Ar { get; set; }
            public int NapokSzama { get; set; }

            public Uticel(string uticelNev, string orszag, int ar, int napokSzama)
            {
                UticelNev = uticelNev;
                Orszag = orszag;
                Ar = ar;
                NapokSzama = napokSzama;
                
            } 
        }

        public MainWindow()
        {
            InitializeComponent();

            List<Uticel> uticelok = new List<Uticel>();
            uticelok.Add(new Uticel("Tenerife", "Spanyolország", 420000, 7));
            uticelok.Add(new Uticel("Bali", "Indonézia", 650000, 10));
            uticelok.Add(new Uticel("Párizs", "Franciaország", 180000, 4));

            dgUticelok.ItemsSource = uticelok;

            WindowState = WindowState.Maximized;
            
        }
    }
}