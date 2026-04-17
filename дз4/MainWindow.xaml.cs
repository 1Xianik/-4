using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace дз4
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var border = (Border)sender;
            var label = (Label)border.Child;

            DragDrop.DoDragDrop(border, label.Content.ToString(), DragDropEffects.Copy);

            border.Opacity = 0.5;
        }

        private void Border_MouseUp(object sender, MouseButtonEventArgs e)
        {
            var border = (Border)sender;
            border.Opacity = 1.0;
        }

        private void txtTarget_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                string text = (string)e.Data.GetData(DataFormats.Text);

                if (sender is TextBlock textBlock)
                {
                    textBlock.Text = text;
                    textBlock.Foreground = Brushes.Black;
                    textBlock.Background = Brushes.White;
                }
            }
        }
    }
}