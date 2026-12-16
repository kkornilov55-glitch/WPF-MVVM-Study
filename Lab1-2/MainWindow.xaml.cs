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

namespace Lab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var mainColors = new Color[10]
            {
                new Color("Абсолютный черный", "#000000"),
                new Color("Масляно-черный", "#0C0C0C"),
                new Color("Графитовый черный", "#1C1C1C"),
                new Color("Темный древесный уголь", "#242424"),
                new Color("Антрацитовый", "#2F3542"),
                new Color("Оникс", "#353839"),
                new Color("Эбеновое дерево", "#3D3D3D"),
                new Color("Древесный уголь", "#4A4A4A"),
                new Color("Углеродный", "#555555"),
                new Color("Поблекший черный", "#666666")
            };

            var subColors = new Color[10]
            {
                new Color("Полуночный синий", "#191970"),
                new Color("Темно-синий", "#000080"),
                new Color("Кобальтовый синий", "#0047AB"),
                new Color("Королевский синий", "#4169E1"),
                new Color("Васильковый", "#6495ED"),
                new Color("Защитно-синий", "#1E90FF"),
                new Color("Капри", "#00BFFF"),
                new Color("Небесно-голубой", "#87CEEB"),
                new Color("Светло-небесный", "#87CEFA"),
                new Color("Светло-голубой", "#ADD8E6")
            };

            var successColors = new Color[10]
            {
                new Color("Темно-зеленый", "#004d00"),
                new Color("Лесной зеленый", "#228B22"),
                new Color("Морская зелень", "#2E8B57"),
                new Color("Нефритовый", "#00A86B"),
                new Color("Изумрудный", "#50C878"),
                new Color("Зеленое яблоко", "#4CBB17"),
                new Color("Лаймовый", "#32CD32"),
                new Color("Пастельно-зеленый", "#77DD77"),
                new Color("Светло-зеленый", "#90EE90"),
                new Color("Мятный", "#98FF98")
            };

            var errorColors = new Color[10]
            {
                new Color("Бордовый", "#800000"),
                new Color("Темно-красный", "#8B0000"),
                new Color("Карминовый", "#960018"),
                new Color("Огненный кирпич", "#B22222"),
                new Color("Багровый", "#DC143C"),
                new Color("Алый", "#FF2400"),
                new Color("Чистый красный", "#FF0000"),
                new Color("Томатный", "#FF6347"),
                new Color("Коралловый", "#FF7F50"),
                new Color("Светло-коралловый", "#F08080")
            };

            var infoColors = new Color[10]
            {
                new Color("Глубокий чирковый", "#004C4C"),
                new Color("Чирковый (Teal)", "#008080"),
                new Color("Сине-зеленый", "#0D98BA"),
                new Color("Церулеум", "#007BA7"),
                new Color("Стальной синий", "#4682B4"),
                new Color("Темно-бирюзовый", "#00CED1"),
                new Color("Бирюзовый", "#40E0D0"),
                new Color("Светло-морской", "#20B2AA"),
                new Color("Аквамарин", "#7FFFD4"),
                new Color("Бледно-голубой", "#AFEEEE")
            };

            MainColorDataGrid.ItemsSource = mainColors;
            SubColorDataGrid.ItemsSource = subColors;
            SuccessColorDataGrid.ItemsSource = successColors;
            ErrorColorDataGrid.ItemsSource = errorColors;
            InfoColorDataGrid.ItemsSource = infoColors;
        }
    }
}