using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace VNotePad
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                this.DragMove();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (FileName.Text.Last() != '*')
            {
                FileName.Text += "*";
            }

            ((TextBox)sender).ScrollToEnd();
        }

    }
}