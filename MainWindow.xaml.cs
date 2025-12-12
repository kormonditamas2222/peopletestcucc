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

namespace PeopleProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        People p = new People();
        public MainWindow()
        {
            InitializeComponent();
            lb_eletkorok.ItemsSource = p.Eletkorok;
        }
        
        private void btn_be_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                p.UjSzemely(int.Parse(tbox_be.Text));
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Számot adj meg!");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_atlag_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                p.AtlagEletkor(int.Parse(tbox_min.Text), int.Parse(tbox_max.Text));
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Számot adj meg!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}