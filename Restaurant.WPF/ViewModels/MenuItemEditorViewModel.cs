
using RestaurantManagementSystem.Commands;
using RestaurantManagementSystem.Models;

namespace RestaurantManagementSystem.ViewModels;

public sealed class MenuItemEditorViewModel : BaseViewModel
{
    string type = "Dish";
    string name = "";

    Guid sourceId = Guid.NewGuid();

    decimal price;

    double weight = 250;
    double volume = 250;
    double calories = 100;

    int cooking = 15;

    bool alcoholic;
    bool sugar = true;
    bool cooling;

    public MenuItemEditorViewModel(MenuItem? source)
    {
        if (source is not null)
            sourceId = source.Id;

        if (source is Dish d)
        {
            type = "Dish";
            name = d.Name;
            price = d.Price;
            weight = d.Weight;
            calories = d.Calories100g;
            cooking = d.CookingMinutes;
        }
        else if (source is Drink r)
        {
            type = "Drink";
            name = r.Name;
            price = r.Price;
            volume = r.Volume;
            calories = r.Calories100g;
            alcoholic = r.IsAlcoholic;
        }
        else if (source is Dessert s)
        {
            type = "Dessert";
            name = s.Name;
            price = s.Price;
            weight = s.Weight;
            calories = s.Calories100g;
            sugar = s.HaSugar;
            cooling = s.RequiresCooling;
        }

        SaveCommand = new(_ => Save());
    }

    public string[] Types { get; } =
    [
        "Dish",
        "Drink",
        "Dessert"
    ];

    public string Type
    {
        get => type;
        set
        {
            Set(ref type, value);

            Changed(nameof(IsDish));
            Changed(nameof(IsDrink));
            Changed(nameof(IsDessert));
        }
    }

    public bool IsDish => Type == "Dish";
    public bool IsDrink => Type == "Drink";
    public bool IsDessert => Type == "Dessert";

    public string Name
    {
        get => name;
        set => Set(ref name, value);
    }

    public decimal Price
    {
        get => price;
        set => Set(ref price, value);
    }

    public double Weight
    {
        get => weight;
        set => Set(ref weight, value);
    }

    public double Volume
    {
        get => volume;
        set => Set(ref volume, value);
    }

    public double Calories100g
    {
        get => calories;
        set => Set(ref calories, value);
    }

    public int CookingMinutes
    {
        get => cooking;
        set => Set(ref cooking, value);
    }

    public bool IsAlcoholic
    {
        get => alcoholic;
        set => Set(ref alcoholic, value);
    }

    public bool HasSugar
    {
        get => sugar;
        set => Set(ref sugar, value);
    }

    public bool RequiresCooling
    {
        get => cooling;
        set => Set(ref cooling, value);
    }

    public string Error { get; private set; } = "";

    public MenuItem? Result { get; private set; }

    public RelayCommand SaveCommand { get; }

    void Save()
    {
        try
        {
            MenuItem item = Type switch
            {
                "Drink" => new Drink
                {
                    Volume = Volume,
                    Calories100g = Calories100g,
                    IsAlcoholic = IsAlcoholic
                },

                "Dessert" => new Dessert
                {
                    Weight = Weight,
                    Calories100g = Calories100g,
                    HaSugar = HasSugar,
                    RequiresCooling = RequiresCooling
                },

                _ => new Dish
                {
                    Weight = Weight,
                    Calories100g = Calories100g,
                    CookingMinutes = CookingMinutes
                }
            };

            item.Id = sourceId;
            item.Name = Name.Trim();
            item.Price = Price;

            item.Validate();

            Result = item;
            Error = "";

            Changed(nameof(Result));
            Changed(nameof(Error));
        }
        catch (Exception e)
        {
            Error = e.Message;
            Changed(nameof(Error));
        }
    }
}
