using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace RestaurantManagementSystem.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void Changed([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new(propertyName));
    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value; Changed(propertyName);
        return true;
    }
}
