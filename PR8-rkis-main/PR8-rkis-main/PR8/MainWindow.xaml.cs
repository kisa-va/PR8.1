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

namespace PR8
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

        private void btnAutorisation_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
            Window2 dialog = new Window2();
            bool? result = dialog.ShowDialog();
        }

        private void emailBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (emailBox.Text == "e-mail")
                emailBox.Text = string.Empty;
        }
    }
}
