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
        public TownControl townControl = new TownControl();
        public int countTowns { get; set; }
        public int current_count_objects { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            countTowns = -1;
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
                createMass();
                MessageBox.Show($"Было задано {countTowns} записей");
            }
            else
            {
                MessageBox.Show("Некорректный ввод количества. Введите целое положительное число");
            }
        }

        private void btnCreateObject_Click(object sender, RoutedEventArgs e)
        {
            if (countTowns == -1)
            {
                MessageBox.Show("Сначала задайте количество объектов");
                return;
            }
            if (current_count_objects == countTowns)
            {
                MessageBox.Show("Массив объектов переполнен. Добавление невозможно");
                return;
            }
            string name = txtName.Text;
            if (name == "")
            {
                MessageBox.Show("Введите название города");
                return;
            }
            if (!int.TryParse(txtCountPeople.Text, out int countPeople))
            {
                MessageBox.Show("Некорректный ввод количества населения. Введите целое положительное число");
                return;
            }
            if (countPeople < 0)
            {
                MessageBox.Show("Количество населения не может быть отрицательным. Введите положительное число");
                return;
            }
            if (!int.TryParse(txtPloshad.Text, out int ploshad))
            {
                MessageBox.Show("Некорректный ввод размера площади. Введите целое положительное число");
                return;
            }
            if (countPeople < 0)
            {
                MessageBox.Show("Размер площади не может быть отрицательным. Введите целое положительное число");
                return;
            }
            townControl.towns[current_count_objects] = new Town(name, countPeople, ploshad);
            tblAllObjects.ItemsSource = null;
            tblAllObjects.ItemsSource = townControl.towns;
            current_count_objects++;
        }

        private void btnSaveFile_Click(object sender, RoutedEventArgs e)
        {

        }
        public void createMass()
        {
            townControl.towns = new Town[countTowns];
        }
    }
    public class Town
    {
        public string name { get; set; }
        public int count_people { get; set; }
        public int ploshad { get; set; }
        public Town(string name, int count_people, int ploshad)
        {
            this.name = name;
            this.count_people = count_people;
            this.ploshad = ploshad;
        }
    }
    public class TownControl
    {
        public Town[] towns { get; set; }
        public TownControl()
        {
            
        }
        public void up_sort()
        {

        }
        public void save_file()
        {

        }
    }
}