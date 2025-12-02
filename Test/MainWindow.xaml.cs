using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Test
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int points = 0;

            if (ab.IsChecked == true) { points = points + 1; }
            if (ba.IsChecked == true) { points = points + 1; }
            if (ca.IsChecked == true) { points = points + 1; }
            if (db.IsChecked == true) { points = points + 1; }
            if (eb.IsChecked == true) { points = points + 1; }
            if (fc.IsChecked == true) { points = points + 1; }
            if (gc.IsChecked == true) { points = points + 1; }
            if (hb.IsChecked == true) { points = points + 1; }
            if (jc.IsChecked == true) { points = points + 1; }
            if (kc.IsChecked == true) { points = points + 1; }
            if (lb.IsChecked == true) { points = points + 1; }
            if (mc.IsChecked == true) { points = points + 1; }
            if (na.IsChecked == true) { points = points + 1; }
            if (oc.IsChecked == true) { points = points + 1; }
            if (pc.IsChecked == true) { points = points + 1; }

            if (points <= 5) { MessageBox.Show($"Вы набрали {points} баллов, вы начинающий геогессер"); }
            if (points <= 10 & points > 5) { MessageBox.Show($"Вы набрали {points} баллов, вы средний геогессер"); }
            if (points <= 15 & points > 10) { MessageBox.Show($"Вы набрали {points} баллов, вы крутой геогессер"); }
        }

        private void aa_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void pc_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
