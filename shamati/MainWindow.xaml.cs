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

namespace shamati
{
    public partial class MainWindow : Window
    {
        private string[,] board = new string[8, 8];
        private Image[,] pieceImages = new Image[8, 8];

        // ✅ Убран параметр из конструктора
        public MainWindow()
        {
            InitializeComponent();
            InitializeBoard();
            DrawBoard();
        }

        private void InitializeBoard()
        {
            // ✅ Убрано .png в именах фигур
            // Белые пешки
            for (int i = 0; i < 8; i++)
                board[6, i] = "wp";

            // Черные пешки
            for (int i = 0; i < 8; i++)
                board[1, i] = "bp";

            // Остальные фигуры
            board[0, 0] = "br"; board[0, 1] = "bn"; board[0, 2] = "bb"; board[0, 3] = "bq";
            board[0, 4] = "bk"; board[0, 5] = "bb"; board[0, 6] = "bn"; board[0, 7] = "br";

            board[7, 0] = "wr"; board[7, 1] = "wn"; board[7, 2] = "wb"; board[7, 3] = "wq";
            board[7, 4] = "wk"; board[7, 5] = "wb"; board[7, 6] = "wn"; board[7, 7] = "wr";
        }

        private void DrawBoard()
        {
            // Создаем строки и столбцы
            for (int i = 0; i < 8; i++)
            {
                ChessGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
                ChessGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var cell = new Grid();

                    var rect = new Rectangle();
                    rect.Fill = (row + col) % 2 == 0 ?
                        new SolidColorBrush(Colors.White) :
                        new SolidColorBrush(Colors.BurlyWood);
                    cell.Children.Add(rect);

                    string piece = board[row, col];
                    if (!string.IsNullOrEmpty(piece))
                    {
                        var img = new Image();
                        // ✅ Путь к файлу из корня решения
                        string imagePath = System.IO.Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "..", "..", "..", "Photo",
                            $"{piece}.png"
                        );

                        // ✅ Проверяем, существует ли файл
                        if (System.IO.File.Exists(imagePath))
                        {
                            img.Source = new BitmapImage(new Uri(imagePath));
                        }
                        else
                        {
                            // Для отладки — можно добавить текст
                            var textBlock = new TextBlock
                            {
                                Text = "?",
                                Foreground = Brushes.Red,
                                HorizontalAlignment = HorizontalAlignment.Center,
                                VerticalAlignment = VerticalAlignment.Center
                            };
                            cell.Children.Add(textBlock);
                        }

                        img.Stretch = Stretch.Uniform;
                        img.HorizontalAlignment = HorizontalAlignment.Center;
                        img.VerticalAlignment = VerticalAlignment.Center;
                        img.Margin = new Thickness(5);
                        cell.Children.Add(img);
                        pieceImages[row, col] = img;
                    }

                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, col);
                    ChessGrid.Children.Add(cell);
                }
            }
        }
    }
}