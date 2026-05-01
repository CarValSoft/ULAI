using System.Windows;
using ULAI.ViewModels;

namespace ULAI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel("data");
    }
}
