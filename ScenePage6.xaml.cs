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
    /// Логика взаимодействия для ScenePage6.xaml
    /// </summary>
    public partial class ScenePage6 : Page
    {
        public ScenePage6()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var dialog = MessageBox.Show("Вы уверены в том, что хотите прикоснуться к частице космического господства?", "Осторожно", MessageBoxButton.YesNo, MessageBoxImage.Error);
            if (dialog == MessageBoxResult.Yes)
            {
                NavigationService.Navigate(new NamePage());
            }
            else
            {
                NavigationService.Navigate(new ERRORPage());
            }
        }

        private void ErrorBut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ERRORPage());
        }
    }
}
