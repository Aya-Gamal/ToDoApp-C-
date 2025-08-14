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
using ToDoAPP.shared.models;
using ToDoAPP.shared.services;
using ToDoAPP.shared.services.CategoryServices;

namespace ToDoWindow
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ICategoryService _categoryService;
        public MainWindow()
        {
            InitializeComponent();
            //_categoryService = new CategoryService();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var categories = _categoryService.GetCategories();
            gridCategories.ItemsSource = categories;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var allCategories = gridCategories.ItemsSource.Cast<CategoryReadModal>().ToList();
            //var newCategory = _categoryService.Add(new CategoryDto(txtCategory.Text));
            //allCategories.Add(newCategory);
            gridCategories.ItemsSource = allCategories;
        }
    }
}