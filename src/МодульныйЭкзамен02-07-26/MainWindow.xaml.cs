using System.IO;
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
    public partial class MainWindow : Window
    {
        public TownControl townControl = new TownControl();
        public int countTowns { get; set; }
        public int current_count_objects { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            countTowns = -1;
            current_count_objects = 0;
        }

        private void btnCountObjects_Click(object sender, RoutedEventArgs e)
        {
            
            if (int.TryParse(txtCount.Text, out int cnt))
            {
                if (cnt <= 0)
                {
                    MessageBox.Show("Количество не может быть отрицательным или нулевым. Введите положительное число");
                    return;
                }
                if (countTowns > 0)
                {
                    MessageBox.Show("Количество объектов уже задано");
                    return;
                }
                
                countTowns = cnt;
                townControl.towns = new Town[countTowns];
                MessageBox.Show($"Было задано {countTowns} записей");
                txtCount.Text = null;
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
            current_count_objects++;
            

            Town[] temp = new Town[current_count_objects];
            for (int i = 0; i < current_count_objects; i++)
            {
                temp[i] = townControl.towns[i];
            }

            tblAllObjects.ItemsSource = temp;

            txtName.Text = null;
            txtCountPeople.Text = null;
            txtPloshad.Text = null;
        }

        private void btnSaveFile_Click(object sender, RoutedEventArgs e)
        {
            if (current_count_objects == 0)
            {
                MessageBox.Show("Нет данных для сохранения");
                return;
            }
            townControl.save_file();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!(current_count_objects > 1))
            {
                MessageBox.Show("Сортировать одну запись нельзя");
                return;
            }
            townControl.up_sort(current_count_objects);
            tblAllObjects.ItemsSource = null;
            Town[] temp = new Town[current_count_objects];
            for (int i = 0; i < current_count_objects; i++)
            {
                temp[i] = townControl.towns[i];
            }

            tblAllObjects.ItemsSource = temp;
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
        public void up_sort(int current_count)
        {
            int n = current_count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j > n - i - 1; j++)
                {
                    if (towns[j].ploshad < towns[j + 1].ploshad)
                    {
                        var temp = towns[j];
                        towns[j] = towns[j + 1];
                        towns[j + 1] = temp;
                        temp = null;
                    }
                    else if (towns[j].count_people < towns[j + 1].count_people)
                    {
                        var temp = towns[j];
                        towns[j] = towns[j + 1];
                        towns[j + 1] = temp;
                        temp = null;
                    }
                }
            }
        }
        public void save_file()
        {
            int n = towns.Length;
            string words = "Название города      Население Площадь\n";
            for (int i = 0; i < n; i++)
            {
                words += $"{towns[i].name, -20} {towns[i].count_people, -9} {towns[i].ploshad}\n";
            }
            File.Delete("file.txt");
            File.WriteAllText("file.txt", words);
            MessageBox.Show("Файл был сохранён по пути: \\src\\МодульныйЭкзамен02-07-26\\bin\\Debug\\net10.0-windows\\file.txt");
        }
    }
}