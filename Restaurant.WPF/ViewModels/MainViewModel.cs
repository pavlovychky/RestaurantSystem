
using System.Collections.ObjectModel;
using System.Windows.Media;
using Microsoft.Extensions.Logging;
using RestaurantManagementSystem.Application.Services;
using RestaurantManagementSystem.Application.Interfaces;
using RestaurantManagementSystem.Commands;
using RestaurantManagementSystem.Managers;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    readonly MenuService menu;
    readonly OrderService orders;
    readonly ISettingsService settings;
    readonly ILogger<MainViewModel> log;
    readonly DialogManager dialogs;
    readonly IEventLogReader eventLogReader;

    string page = "Dashboard";
    string search = "";
    string logSearch = "";
    string category = "Усі категорії";
    string statusFilter = "Усі статуси";
    string fulfilmentFilter = "Будь-який тип";
    string status = "Готово";

    MenuItem? selected;
    Order? selectedOrder;

    int age = 25;
    int load;
    int max = 60;
    int quantity = 1;

    bool delivery;
    bool cooling;

    string restaurantName = "";
    string restaurantAddress = "";
    string restaurantPhone = "";

    public MainViewModel(
        MenuService menu,
        OrderService orders,
        ISettingsService settings,
        ILogger<MainViewModel> log,
        DialogManager dialogs,
        IEventLogReader eventLogReader)
    {
        this.menu = menu;
        this.orders = orders;
        this.settings = settings;
        this.log = log;
        this.dialogs = dialogs;
        this.eventLogReader = eventLogReader;

        RestaurantName = settings.Info.Name;
        RestaurantAddress = settings.Info.Address;
        RestaurantPhone = settings.Info.Phone;

        Menu = new(menu.Items);
        History = new(orders.Orders);

        Navigate = new(x =>
        {
            Page = x?.ToString() ?? "Dashboard";

            if (Page == "Event Log")
                LoadEventLog();
        });

        AddMenu = new(_ => AddMenuItem());

        EditMenu = new(
            _ => EditMenuItem(),
            _ => Selected is not null
        );

        DeleteMenu = new(
            _ => DeleteMenuItem(),
            _ => Selected is not null
        );

        AddCart = new(
            _ => AddOrderItem(),
            _ => Selected is not null
        );

        RemoveCart = new(x =>
        {
            if (x is OrderDetail d)
            {
                Cart.Remove(d);
                RefreshTotals();
            }
        });

        Checkout = new(
            _ => Submit(),
            _ => Cart.Count > 0
        );

        Details = new(x =>
        {
            if (x is Order o)
                dialogs.ShowOrderDetails(o, orders);
        });

        ChangeStatus = new(x =>
        {
            if (x is Order o)
            {
                try
                {
                    dialogs.ChangeOrderStatus(o, orders);
                    Refresh();
                }
                catch (Exception e)
                {
                    Status = e.Message;
                }
            }
        });

        SaveSettings = new(_ => SaveRestaurantSettings());
        RefreshLog = new(_ => LoadEventLog());
    }

    public ObservableCollection<MenuItem> Menu { get; }
    public ObservableCollection<Order> History { get; }
    public ObservableCollection<OrderDetail> Cart { get; } = [];
    public ObservableCollection<string> EventLogEntries { get; } = [];

    public RelayCommand Navigate { get; }
    public RelayCommand AddMenu { get; }
    public RelayCommand EditMenu { get; }
    public RelayCommand DeleteMenu { get; }
    public RelayCommand Delete => DeleteMenu;
    public RelayCommand AddCart { get; }
    public RelayCommand RemoveCart { get; }
    public RelayCommand Checkout { get; }
    public RelayCommand Details { get; }
    public RelayCommand ChangeStatus { get; }
    public RelayCommand SaveSettings { get; }
    public RelayCommand RefreshLog { get; }

    public string Page
    {
        get => page;
        set
        {
            Set(ref page, value);
            Changed(nameof(Title));
        }
    }

    public string Title => Page switch
    {
        "Menu" => "Меню",
        "Create Order" => "Нове замовлення",
        "Orders" => "Замовлення",
        "Settings" => "Налаштування",
        "Event Log" => "Журнал подій",
        _ => "Огляд ресторану"
    };

    public string Search
    {
        get => search;
        set
        {
            Set(ref search, value);
            RefreshFilters();
        }
    }

    public string CategoryFilter
    {
        get => category;
        set
        {
            Set(ref category, value);
            RefreshFilters();
        }
    }

    public string StatusFilter
    {
        get => statusFilter;
        set
        {
            Set(ref statusFilter, value);
            RefreshFilters();
        }
    }

    public string FulfilmentFilter
    {
        get => fulfilmentFilter;
        set
        {
            Set(ref fulfilmentFilter, value);
            RefreshFilters();
        }
    }

    public string[] Categories { get; } =
    [
        "Усі категорії",
        "Страва",
        "Напій",
        "Десерт"
    ];

    public string[] Statuses { get; } =
    [
        "Усі статуси",
        "New",
        "Preparing",
        "Ready",
        "Completed",
        "Cancelled"
    ];

    public string[] FulfilmentTypes { get; } =
    [
        "Будь-який тип",
        "Доставка",
        "Самовивіз"
    ];

    public IEnumerable<MenuItem> FilteredMenu =>
        Menu.Where(x =>
            (string.IsNullOrWhiteSpace(Search) ||
             x.Name.Contains(Search, StringComparison.CurrentCultureIgnoreCase)) &&
            (CategoryFilter == "Усі категорії" ||
             x.Category == CategoryFilter)
        );

    public IEnumerable<Order> FilteredOrders =>
        History.Where(x =>
            (string.IsNullOrWhiteSpace(Search) ||
             x.Number.Contains(Search, StringComparison.OrdinalIgnoreCase) ||
             x.ItemsSummary.Contains(Search, StringComparison.CurrentCultureIgnoreCase)) &&
            (StatusFilter == "Усі статуси" ||
             x.Status == StatusFilter) &&
            (FulfilmentFilter == "Будь-який тип" ||
             (FulfilmentFilter == "Доставка") == x.Delivery)
        );

    public string LogSearch
    {
        get => logSearch;
        set
        {
            if (Set(ref logSearch, value))
                Changed(nameof(FilteredEventLog));
        }
    }

    public IEnumerable<string> FilteredEventLog =>
        EventLogEntries.Where(x =>
            string.IsNullOrWhiteSpace(LogSearch) ||
            x.Contains(LogSearch, StringComparison.CurrentCultureIgnoreCase)
        );

    public int EventLogCount => EventLogEntries.Count;

    public MenuItem? Selected
    {
        get => selected;
        set
        {
            Set(ref selected, value);
            EditMenu.RaiseCanExecuteChanged();
            DeleteMenu.RaiseCanExecuteChanged();
            AddCart.RaiseCanExecuteChanged();
        }
    }

    public Order? SelectedOrder
    {
        get => selectedOrder;
        set => Set(ref selectedOrder, value);
    }

    public string Status
    {
        get => status;
        set
        {
            if (Set(ref status, value))
                Changed(nameof(StatusForeground));
        }
    }

    public Brush StatusForeground =>
        status.Contains("видал", StringComparison.CurrentCultureIgnoreCase)
            ? Brushes.Firebrick
            : new[] { "збереж", "додано", "оформлено", "оновлено" }
                .Any(word => status.Contains(word, StringComparison.CurrentCultureIgnoreCase))
                ? Brushes.ForestGreen
                : Brushes.DarkGoldenrod;

    public Brush StatusBackground =>
        status.Contains("видал", StringComparison.CurrentCultureIgnoreCase)
            ? Brushes.MistyRose
            : new[] { "збереж", "додано", "оформлено", "оновлено" }
                .Any(word => status.Contains(word, StringComparison.CurrentCultureIgnoreCase))
                ? Brushes.Honeydew
                : Brushes.LemonChiffon;

    public int Age
    {
        get => age;
        set => Set(ref age, value);
    }

    public int KitchenLoad
    {
        get => load;
        set => Set(ref load, value);
    }

    public int MaxMinutes
    {
        get => max;
        set => Set(ref max, value);
    }

    public int Quantity
    {
        get => quantity;
        set => Set(ref quantity, value);
    }

    public bool Delivery
    {
        get => delivery;
        set => Set(ref delivery, value);
    }

    public bool CoolingBag
    {
        get => cooling;
        set => Set(ref cooling, value);
    }

    public string RestaurantName
    {
        get => restaurantName;
        set => Set(ref restaurantName, value);
    }

    public string RestaurantAddress
    {
        get => restaurantAddress;
        set => Set(ref restaurantAddress, value);
    }

    public string RestaurantPhone
    {
        get => restaurantPhone;
        set => Set(ref restaurantPhone, value);
    }

    public decimal Total => Cart.Sum(x => x.Total);
    public double Calories => Cart.Sum(x => x.Calories);

    public int MenuCount => Menu.Count;
    public int Dishes => Menu.Count(x => x is Dish);
    public int Drinks => Menu.Count(x => x is Drink);
    public int Desserts => Menu.Count(x => x is Dessert);

    public int OrderCount => History.Count;
    public decimal Revenue => History.Sum(x => x.Total);

    public DateTime Today => DateTime.Today;

    void AddMenuItem()
    {
        var item = dialogs.EditMenuItem(null);

        if (item is null)
            return;

        try
        {
            menu.Add(item);
            Menu.Add(item);
            Selected = item;
            Status = "Позицію меню додано.";
            Refresh();
        }
        catch (Exception e)
        {
            Status = e.Message;
            log.LogWarning(e, "Menu validation failed");
        }
    }

    void EditMenuItem()
    {
        if (Selected is null)
            return;

        var edited = dialogs.EditMenuItem(Selected);

        if (edited is null)
            return;

        try
        {
            menu.Update(edited);

            var index = Menu.ToList().FindIndex(x => x.Id == edited.Id);

            if (index >= 0)
                Menu[index] = edited;

            Selected = edited;
            Status = "Зміни збережено.";
            Refresh();
        }
        catch (Exception e)
        {
            Status = e.Message;
            log.LogError(e, "Menu update failed");
        }
    }

    void DeleteMenuItem()
    {
        if (Selected is null || !dialogs.ConfirmDelete(Selected.Name))
            return;

        try
        {
            menu.Delete(Selected.Id);
            Menu.Remove(Selected);
            Selected = null;
            Status = "Позицію видалено.";
            Refresh();
        }
        catch (Exception e)
        {
            Status = e.Message;
            log.LogError(e, "Menu delete failed");
        }
    }

    void AddOrderItem()
    {
        try
        {
            if (Selected is null)
                throw new ArgumentException("Оберіть позицію меню.");

            Selected.Validate();

            if (Quantity <= 0 || Age < 0 || Age > 120 ||
                KitchenLoad < 0 || MaxMinutes <= 0)
            {
                throw new ArgumentException(
                    "Перевірте вік, завантаження, час і кількість."
                );
            }

            var check = Selected.CanAddToOrder(new()
            {
                CusAge = Age,
                KitchLoad = KitchenLoad,
                MaxMinutes = MaxMinutes,
                Delivery = Delivery,
                CoolingBag = CoolingBag
            });

            if (!check.CanOrder)
            {
                Status = check.Reason;
                log.LogWarning("Order refused: {Reason}", check.Reason);
                return;
            }

            var line = Cart.FirstOrDefault(x => x.MenuItemId == Selected.Id);

            if (line is null)
            {
                Cart.Add(new()
                {
                    MenuItemId = Selected.Id,
                    ItemName = Selected.Name,
                    UnitPrice = Selected.Price,
                    CaloriesEach = Selected.Calories,
                    Quantity = Quantity
                });
            }
            else
            {
                line.Quantity += Quantity;
            }

            RefreshTotals();
            Status = "Позицію додано.";
            log.LogInformation(
                "Order item validated: {Name}",
                Selected.Name
            );
        }
        catch (Exception e)
        {
            Status = e.Message;
            log.LogWarning(e, "Invalid order input");
        }
    }

    void Submit()
    {
        if (Cart.Count == 0)
            return;

        try
        {
            orders.Add(new()
            {
                Items = Cart.Select(x => new OrderDetail
                {
                    MenuItemId = x.MenuItemId,
                    ItemName = x.ItemName,
                    UnitPrice = x.UnitPrice,
                    CaloriesEach = x.CaloriesEach,
                    Quantity = x.Quantity
                }).ToList(),

                Delivery = Delivery,
                CustomerAge = Age,
                KitchenLoad = KitchenLoad,
                MaxMinutes = MaxMinutes,
                CoolingBag = CoolingBag
            });

            History.Insert(0, orders.Orders[0]);
            Cart.Clear();

            Refresh();
            Status = "Замовлення оформлено.";
        }
        catch (Exception e)
        {
            Status = "Не вдалося зберегти замовлення.";
            log.LogError(e, "Checkout failed");
        }
    }

    void SaveRestaurantSettings()
    {
        if (string.IsNullOrWhiteSpace(RestaurantName))
        {
            Status = "Назва ресторану не може бути порожньою.";
            return;
        }

        try
        {
            settings.Info.Name = RestaurantName.Trim();
            settings.Info.Address = RestaurantAddress.Trim();
            settings.Info.Phone = RestaurantPhone.Trim();

            settings.Save();
            Status = "Налаштування збережено.";
        }
        catch (Exception e)
        {
            Status = "Не вдалося зберегти налаштування.";
            log.LogError(e, "Settings save failed");
        }
    }

    void LoadEventLog()
    {
        try
        {
            EventLogEntries.Clear();

            foreach (var entry in eventLogReader.ReadLatestFirst())
                EventLogEntries.Add(entry);

            Changed(nameof(EventLogCount));
            Changed(nameof(FilteredEventLog));

            Status = $"Журнал оновлено. Записів: {EventLogCount}.";
        }
        catch (Exception e)
        {
            Status = "Не вдалося прочитати журнал подій.";
            log.LogError(e, "Event log read failed");
        }
    }

    void RefreshTotals()
    {
        Changed(nameof(Total));
        Changed(nameof(Calories));

        Checkout.RaiseCanExecuteChanged();
    }

    void RefreshFilters()
    {
        Changed(nameof(FilteredMenu));
        Changed(nameof(FilteredOrders));
    }

    void Refresh()
    {
        RefreshTotals();
        RefreshFilters();

        Changed(nameof(MenuCount));
        Changed(nameof(Dishes));
        Changed(nameof(Drinks));
        Changed(nameof(Desserts));
        Changed(nameof(OrderCount));
        Changed(nameof(Revenue));
    }
}
