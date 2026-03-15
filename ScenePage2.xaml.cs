using System;
using System.Collections.Generic;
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

namespace VelikiyMagerico
{
    /// <summary>
    /// Логика взаимодействия для ScenePage2.xaml
    /// </summary>
    public partial class ScenePage2 : Page
    {
        public ScenePage2()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ScenePage3()); 
        }
    }
}
