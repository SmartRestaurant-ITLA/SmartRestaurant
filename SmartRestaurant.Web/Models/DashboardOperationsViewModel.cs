
namespace SmartRestaurant.Web.Models;

public class DashboardOperationsViewModel
{
    public decimal? TodayRevenue { get; set; }
    public int? TodayOrders { get; set; }
    public int? TodayReservations { get; set; }

    public IReadOnlyList<DashboardSalesPoint>? WeeklySales { get; set; }
    public IReadOnlyList<DashboardTableItem>? Tables { get; set; }
    public IReadOnlyList<DashboardReservationItem>? Reservations { get; set; }
    public IReadOnlyList<DashboardOrderItem>? RecentOrders { get; set; }
}

public record DashboardSalesPoint(
    string Label,
    decimal Amount
);

public enum DashboardTableState
{
    Available,
    Occupied,
    Reserved,
    Inactive
}

public record DashboardTableItem(
    int Id,
    int Number,
    int Capacity,
    DashboardTableState State
);

public record DashboardReservationItem(
    int Id,
    string CustomerName,
    DateTime StartTime,
    int Guests,
    string Status
);

public record DashboardOrderItem(
    int Id,
    string TableName,
    int ItemCount,
    string Status
);
