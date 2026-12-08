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
    private readonly IDashboardService _dashboardService;
    private readonly ITableAvailabilityService _tableAvailabilityService;
    private readonly ReservationService _reservationService;

    public DashboardController(
        IDashboardService dashboardService,
        ITableAvailabilityService tableAvailabilityService,
        ReservationService reservationService)
    {
        _dashboardService = dashboardService;
        _tableAvailabilityService = tableAvailabilityService;
        _reservationService = reservationService;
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
        var todayReservations = GetTodayReservations();

        var operations = new DashboardOperationsViewModel
        {
            Tables = await GetTablesAsync(ct),
            TodayReservations = todayReservations.Count,
            Reservations = todayReservations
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
}