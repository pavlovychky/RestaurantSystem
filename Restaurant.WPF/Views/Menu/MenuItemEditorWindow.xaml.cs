using System.Windows;using RestaurantManagementSystem.ViewModels;
namespace RestaurantManagementSystem.Views.Menu;
public partial class MenuItemEditorWindow:Window { readonly MenuItemEditorViewModel vm;public MenuItemEditorWindow(MenuItemEditorViewModel vm){InitializeComponent();this.vm=vm;DataContext=vm;}void Save_Click(object sender,RoutedEventArgs e){vm.SaveCommand.Execute(null);if(vm.Result is not null)DialogResult=true;} }
