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

namespace МодульныйЭкзамен02_07_26
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public TownControl townControl { get; set; }
        public int countTowns { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            countTowns = 0;
        }

        private void btnCountObjects_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtCount.Text, out int cnt))
            {
                if (countTowns == cnt)
                {
                    return;
                }
                if (cnt <= 0)
                {
                    MessageBox.Show("Количество не может быть отрицательным или нулевым. Введите положительное число");
                    return;
                }
                countTowns = cnt;
                MessageBox.Show($"Было задано {countTowns} записей");
            }
            else
            {
                MessageBox.Show("Некорректный ввод количества. Введите целое положительное число");
            }
        }

        private void btnCreateObject_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnSaveFile_Click(object sender, RoutedEventArgs e)
        {

        }
    }
    public class Town
    {
        public string name { get; set; }
        public int count_people { get; set; }
        public float ploshad { get; set; }
        public Town(string name, int count_people, float ploshad)
        {
            this.name = name;
            this.count_people = count_people;
            this.ploshad = ploshad;
        }
    }
    public class TownControl
    {
        public Town[] towns { get; set; }
        public TownControl(Town[] town)
        {
            this.towns = town;
        }
        public void up_sort()
        {

        }
        public void save_file()
        {

        }
    }
}