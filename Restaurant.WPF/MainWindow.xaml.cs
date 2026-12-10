using System.Windows; 
using RestaurantManagementSystem.ViewModels;
namespace RestaurantManagementSystem;
public partial class MainWindow:Window { 
    public MainWindow(MainViewModel vm) {
        InitializeComponent();
        DataContext = vm;
    } 
}

