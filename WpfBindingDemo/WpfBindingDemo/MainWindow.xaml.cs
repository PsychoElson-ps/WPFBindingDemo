using System.Windows;

namespace WpfBindingDemo
{
    public partial class MainWindow : Window
    {
        private PersonViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new PersonViewModel();
            _viewModel.Name = "Начальный текст";
            this.DataContext = _viewModel;
        }

        private void ChangeText_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Name = "Обновлённый текст!";
        }
    }
}