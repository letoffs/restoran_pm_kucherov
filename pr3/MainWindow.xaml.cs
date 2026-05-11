using System;
using System.Windows;

namespace pr3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            fr_content.Navigate(new autho());
            fr_content.ContentRendered += frContent_ContentRendered;
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (fr_content.CanGoBack)
                fr_content.GoBack();
        }

        private void frContent_ContentRendered(object sender, EventArgs e)
        {
            if (fr_content.CanGoBack)
                btnBack.Visibility = Visibility.Visible;
            else
                btnBack.Visibility = Visibility.Hidden;
        }
    }
}