namespace RestaurantManagementSystem.Models;

public sealed class Order : System.ComponentModel.INotifyPropertyChanged
{
    string status = "New";
    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public List<OrderDetail> Items { get; set; } = [];
    public string Status
    {
        get => status;
        set
        {
            if (status == value) return;
            status = value;
            PropertyChanged?.Invoke(this, new(nameof(Status)));
        }
    }
    public bool Delivery { get; set; }
    public int CustomerAge { get; set; }
    public int KitchenLoad { get; set; }
    public int MaxMinutes { get; set; }
    public bool CoolingBag { get; set; }
    public decimal Total => Items.Sum(x => x.Total);
    public double Calories => Items.Sum(x => x.Calories);
    public string Number => Id.ToString("N")[..8].ToUpperInvariant();
    public string FulfilmentType => Delivery ? "Доставка" : "Самовивіз";
    public string ItemsSummary => string.Join(", ", Items.Select(x => $"{x.ItemName} ×{x.Quantity}"));
    public void AddItem(OrderDetail detail)
    {
        if (detail.Quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(detail), "Кількість має бути більшою за нуль.");
        if (detail.UnitPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(detail), "Ціна не може бути від’ємною.");
        var existing = Items.FirstOrDefault(x => x.MenuItemId == detail.MenuItemId); if (existing is null) Items.Add(detail);
        else existing.Quantity += detail.Quantity;
    }
    public bool RemoveItem(Guid menuItemId)
    {
        var detail = Items.FirstOrDefault(x => x.MenuItemId == menuItemId);
        return detail is not null && Items.Remove(detail);
    }
    public void ChangeStatus(string status)
    {
        if (!Enum.TryParse<OrderStatus>(status, out var next))
            throw new ArgumentException("Невідомий статус замовлення.", nameof(status));
        if (Status == status) return;
        var allowed = Status switch
        {
            "New" => next is OrderStatus.Preparing
            or OrderStatus.Cancelled,
            "Preparing" => next is OrderStatus.Ready
            or OrderStatus.Cancelled,
            "Ready" => next is OrderStatus.Completed
            or OrderStatus.Cancelled,
            _ => false
        }; if (!allowed)
            throw new InvalidOperationException($"Недопустимий перехід статусу {Status} → {status}.");
        Status = status;
    }
}
