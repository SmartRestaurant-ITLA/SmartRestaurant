using Microsoft.AspNetCore.Mvc;
using SmartRestaurant.Application.DTOs.Tables;
using SmartRestaurant.Application.Interfaces;
using SmartRestaurant.Application.Interfaces.Services;
using SmartRestaurant.Application.Services;
using SmartRestaurant.Domain.Enums;
using SmartRestaurant.Web.Models;

namespace SmartRestaurant.Web.Controllers;

public class DashboardController : Controller
{
    private const int RecentOrdersCount = 4;

    private readonly IDashboardService _dashboardService;
    private readonly ITableAvailabilityService _tableAvailabilityService;
    private readonly ReservationService _reservationService;
    private readonly IOrderService _orderService;

    public DashboardController(
        IDashboardService dashboardService,
        ITableAvailabilityService tableAvailabilityService,
        ReservationService reservationService,
        IOrderService orderService)
    {
        _dashboardService = dashboardService;
        _tableAvailabilityService = tableAvailabilityService;
        _reservationService = reservationService;
        _orderService = orderService;
    }

    // GET /Dashboard
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var summary = await _dashboardService.GetSummaryAsync(ct);

        var model = new DashboardViewModel
        {
            Inventory = summary.Inventory,
            Sales = summary.Sales,
            GeneratedAt = DateTime.Now
        };

        // Datos operativos que la vista lee en ViewData["Operations"].
        // Se consultan uno tras otro porque comparten la misma conexión a la base de datos.
        var tables = await GetTablesAsync(ct);
        var todayReservations = GetTodayReservations();
        var orders = await _orderService.GetAllAsync(ct);

        var operations = new DashboardOperationsViewModel
        {
            Tables = tables,
            TodayReservations = todayReservations.Count,
            Reservations = todayReservations,
            TodayOrders = orders.Count(o => o.CreatedAt.Date == DateTime.Today && o.Status != OrderStatus.Cancelled),
            RecentOrders = orders
                .OrderByDescending(o => o.CreatedAt)
                .Take(RecentOrdersCount)
                .Select(o => new DashboardOrderItem(o.Id, $"Mesa {o.TableNumber}", o.DetailCount, ToOrderLabel(o.Status)))
                .ToList()
        };
        ViewData["Operations"] = operations;

        return View(model);
    }

    // Mesas: estado actual de cada una (disponible, reservada, ocupada o inactiva).
    private async Task<IReadOnlyList<DashboardTableItem>> GetTablesAsync(CancellationToken ct)
    {
        var tables = await _tableAvailabilityService.GetOperationalStatusesAsync(DateTime.Now, ct);

        return tables
            .OrderBy(t => t.Number)
            .Select(t => new DashboardTableItem(t.Id, t.Number, t.Capacity, ToDashboardState(t.State)))
            .ToList();
    }

    private static DashboardTableState ToDashboardState(TableOperationalState state) => state switch
    {
        TableOperationalState.Occupied => DashboardTableState.Occupied,
        TableOperationalState.Reserved => DashboardTableState.Reserved,
        TableOperationalState.Inactive => DashboardTableState.Inactive,
        _ => DashboardTableState.Available
    };

    // Reservas: las de hoy, sin contar las canceladas, ordenadas por hora.
    private IReadOnlyList<DashboardReservationItem> GetTodayReservations()
    {
        var today = DateTime.Today;

        return _reservationService.GetReservations()
            .Where(r => r.StartAt.Date == today && r.Status != ReservationStatus.Cancelled)
            .OrderBy(r => r.StartAt)
            .Select(r => new DashboardReservationItem(
                r.Id, r.CustomerName, r.StartAt, r.PartySize, ToReservationLabel(r.Status)))
            .ToList();
    }

    private static string ToReservationLabel(ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "Pendiente",
        ReservationStatus.Confirmed => "Confirmada",
        ReservationStatus.Completed => "Completada",
        _ => "Cancelada"
    };

    // Pedidos: mismo texto de estado que usa la página de Pedidos.
    private static string ToOrderLabel(OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Pendiente",
        OrderStatus.InPreparation => "En preparación",
        OrderStatus.Served => "Servido",
        _ => "Cancelado"
    };
}