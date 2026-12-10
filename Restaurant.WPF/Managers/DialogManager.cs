using System.Windows;
using RestaurantManagementSystem.Application.Services;
using RestaurantManagementSystem.Models;
using RestaurantManagementSystem.ViewModels;
using RestaurantManagementSystem.Views.Menu;
using RestaurantManagementSystem.Views.Orders;
namespace RestaurantManagementSystem.Managers;

public sealed class DialogManager
{
    public MenuItem? EditMenuItem(MenuItem? item)
    {
        var vm = new MenuItemEditorViewModel(item);
        var window = new MenuItemEditorWindow(vm) { Owner = System.Windows.Application.Current.MainWindow };
        return window.ShowDialog() == true ? vm.Result : null;
    }
    public bool ConfirmDelete(string name)
        => MessageBox.Show(System.Windows.Application.Current.MainWindow, $"Видалити позицію «{name}»? Історія замовлень залишиться без змін.",
            "Підтвердження видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
    public void ShowOrderDetails(Order order, OrderService service)
    {
        new OrderDetailsWindow(order, service)
        { Owner = System.Windows.Application.Current.MainWindow }.ShowDialog();
    }
    public void ChangeOrderStatus(Order order, OrderService service) => ShowOrderDetails(order, service);
}

