using System;
using System.Windows;
using System.Windows.Input;

namespace laba16
{
    public partial class MainWindow : Window
    {
        private Random _random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

      
        private void FleeingButton_MouseEnter(object sender, MouseEventArgs e)
        {
         
            double canvasWidth = PlayCanvas.ActualWidth;
            double canvasHeight = PlayCanvas.ActualHeight;

        
            double buttonWidth = FleeingButton.Width;
            double buttonHeight = FleeingButton.Height;

            
            double maxLeft = canvasWidth - buttonWidth;
            double maxTop = canvasHeight - buttonHeight;

            
            if (maxLeft <= 0 || maxTop <= 0) return;

        
            double newX = _random.NextDouble() * maxLeft;
            double newY = _random.NextDouble() * maxTop;

        
            ButtonTransform.X = newX;
            ButtonTransform.Y = newY;
        }

        private void FleeingButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Поздравляем! Вы победили искусственный интеллект и нажали кнопку!",
                            "Победа!", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}