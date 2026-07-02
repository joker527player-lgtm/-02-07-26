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
        public MainWindow()
        {
            InitializeComponent();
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