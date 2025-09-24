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
using System.Windows.Threading;

namespace pamięć
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Button Button1stClick, Button2ndClick;
        private int attempts = 0;
        private DispatcherTimer timer;
        public MainWindow()
        {

            InitializeComponent();
            turnTimer();
            start_Game();
        }

        private void turnTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
        }
        private void start_Game()
        {
            attempts = 0;
            StatusText.Text = "Liczba prób: 0";
            Button1stClick = Button2ndClick = null;

            var symbole = new List<string>()
            {
                "A" , "B" , "C" , "D" , "E" , "F" , "G", "H", "A" , "B" , "C" , "D" , "E" , "F" , "G", "H"
            };

            Random rand = new Random();
            symbole = symbole.OrderBy(X => rand.Next()).ToList();

            int i = 0;
            foreach (Button btn in GameBoard.Children)
            {
                btn.Content = '?';
                btn.Tag = symbole[i++];
                btn.IsEnabled = true;
            }

        }
        private async void btn_click(object sender, EventArgs e)
        {
            if (timer.IsEnabled) return;
            Button click = sender as Button;
            if (click == null || click.Tag.ToString() != "?")
                return;
            click.Content = click.Tag.ToString();

            if (Button1stClick == null)
            {
                Button1stClick = click;
                return;
            }
            Button2ndClick = click;
            attempts++;
            StatusText.Text = $"Liczba prób {attempts}";


            if (Button1stClick.Tag.ToString() == Button2ndClick.Tag.ToString())
            {
                Button1stClick = Button2ndClick = null;

                if (GameBoard.Children.Cast<Button>().All(b => !b.IsEnabled))
                {
                    StatusText.Text = $"Koniec gry, liczba prób {attempts}";
                }
                else
                {
                    await Task.Delay(100);
                    Button1stClick.Content = "?";
                    Button2ndClick.Content = "?";
                    Button1stClick = Button2ndClick = null;
                }

            }

        }
        private void Restart_game(object sender, EventArgs e)
        {
            start_Game();
        }
    }
}