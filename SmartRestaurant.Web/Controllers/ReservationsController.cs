
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmartRestaurant.Application.Security;
using SmartRestaurant.Application.Services;
using SmartRestaurant.Domain.Entities;
using SmartRestaurant.Domain.Enums;
using SmartRestaurant.Web.ViewModels;

namespace SmartRestaurant.Web.Controllers
{
    [Authorize(Roles = AppRoles.AdminGerenteMesero)]
    public class ReservationsController : Controller
    {
        private readonly ReservationService _reservationService;

        public ReservationsController(
            ReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var tables = _reservationService.GetTables()
                .ToDictionary(table => table.Id);

            var reservations = _reservationService.GetReservations()
                .OrderByDescending(reservation => reservation.StartAt)
                .Select(reservation =>
                    ToListItemViewModel(reservation, tables))
                .ToList();

            return View(reservations);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var model = new CreateReservationViewModel
            {
                StartAt = DateTime.Now.AddHours(1)
            };

            await ReloadAvailableTables(model, null, false, ct);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateReservationViewModel model,
            string command,
            CancellationToken ct)
        {
            if (string.Equals(
                command, "suggest",
                StringComparison.OrdinalIgnoreCase))
            {
                await ReloadAvailableTables(model, null, true, ct);
                return View(model);
            }

            if (!string.Equals(
                command, "confirm",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await ReloadAvailableTables(model, null, true, ct);
                return View(model);
            }

            if (!model.TableId.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.TableId),
                    "Selecciona una mesa disponible.");

                await ReloadAvailableTables(model, null, true, ct);
                return View(model);
            }

            try
            {
                var reservation = await _reservationService.SaveReservation(
                    model.CustomerName,
                    model.StartAt,
                    model.DurationMinutes,
                    model.PartySize,
                    model.TableId.Value,
                    ct: ct);

                reservation = await _reservationService
                    .ConfirmReservation(reservation.Id, ct);

                TempData["Success"] =
                    "La reserva se confirmó correctamente.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = reservation.Id });
            }
            catch (Exception exception)
                when (IsReservationValidationException(exception))
            {
                ModelState.AddModelError(
                    string.Empty, exception.Message);

                await ReloadAvailableTables(model, null, true, ct);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var reservation = _reservationService.GetReservation(id);

            if (reservation is null)
            {
                return NotFound();
            }

            var tables = _reservationService.GetTables()
                .ToDictionary(table => table.Id);

            return View(ToListItemViewModel(reservation, tables));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var reservation = _reservationService.GetReservation(id);

            if (reservation is null)
            {
                return NotFound();
            }

            var model = new EditReservationViewModel
            {
                Id = reservation.Id,
                CustomerName = reservation.CustomerName,
                StartAt = reservation.StartAt,
                PartySize = reservation.PartySize,
                DurationMinutes = reservation.DurationMinutes,
                TableId = reservation.TableId
            };

            await ReloadAvailableTables(model, reservation.Id, false, ct);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditReservationViewModel model,
            string command,
            CancellationToken ct)
        {
            var reservation =
                _reservationService.GetReservation(model.Id);

            if (reservation is null)
            {
                return NotFound();
            }

            if (string.Equals(
                command, "suggest",
                StringComparison.OrdinalIgnoreCase))
            {
                await ReloadAvailableTables(model, model.Id, true, ct);
                return View(model);
            }

            if (!string.Equals(
                command, "save",
                StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await ReloadAvailableTables(model, model.Id, true, ct);
                return View(model);
            }

            if (!model.TableId.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.TableId),
                    "Selecciona una mesa disponible.");

                await ReloadAvailableTables(model, model.Id, true, ct);
                return View(model);
            }

            try
            {
                var updatedReservation =
                    await _reservationService.SaveReservation(
                        model.CustomerName,
                        model.StartAt,
                        model.DurationMinutes,
                        model.PartySize,
                        model.TableId.Value,
                        model.Id,
                        ct);

                TempData["Success"] =
                    "Los cambios de la reserva se guardaron correctamente.";

                return RedirectToAction(
                    nameof(Details),
                    new { id = updatedReservation.Id });
            }
            catch (Exception exception)
                when (IsReservationValidationException(exception))
            {
                ModelState.AddModelError(
                    string.Empty, exception.Message);

                await ReloadAvailableTables(model, model.Id, true, ct);
                return View(model);
            }
        }

        private async Task ReloadAvailableTables(
            CreateReservationViewModel model,
            int? excludedReservationId,
            bool suggestTable,
            CancellationToken ct)
        {
            model.AvailableTables = [];

            if (model.DurationMinutes <= 0 ||
                model.PartySize <= 0)
            {
                model.SuggestedTableId = null;
                model.SuggestedTableDescription = null;
                return;
            }

            try
            {
                var availableTables =
                    await _reservationService.GetAvailableTables(
                        model.StartAt,
                        model.DurationMinutes,
                        model.PartySize,
                        excludedReservationId,
                        ct);

                model.AvailableTables = availableTables
                    .Select(table => new SelectListItem(
                        $"Mesa {table.Number} · capacidad {table.Capacity}",
                        table.Id.ToString(),
                        model.TableId == table.Id))
                    .ToList();

                if (!suggestTable)
                {
                    return;
                }

                var suggestion = availableTables.FirstOrDefault();

                model.SuggestedTableId = suggestion?.Id;

                model.SuggestedTableDescription = suggestion is null
                    ? null
                    : $"Mesa {suggestion.Number} · capacidad {suggestion.Capacity}";

                model.TableId = suggestion?.Id;
            }
            catch (ArgumentOutOfRangeException)
            {
                model.AvailableTables = [];
                model.SuggestedTableId = null;
                model.SuggestedTableDescription = null;
            }
        }

        private async Task ReloadAvailableTables(
            EditReservationViewModel model,
            int? excludedReservationId,
            bool suggestTable,
            CancellationToken ct)
        {
            model.AvailableTables = [];

            if (model.DurationMinutes <= 0 ||
                model.PartySize <= 0)
            {
                model.SuggestedTableId = null;
                model.SuggestedTableDescription = null;
                return;
            }

            try
            {
                var availableTables =
                    await _reservationService.GetAvailableTables(
                        model.StartAt,
                        model.DurationMinutes,
                        model.PartySize,
                        excludedReservationId,
                        ct);

                model.AvailableTables = availableTables
                    .Select(table => new SelectListItem(
                        $"Mesa {table.Number} · capacidad {table.Capacity}",
                        table.Id.ToString(),
                        model.TableId == table.Id))
                    .ToList();

                if (!suggestTable)
                {
                    return;
                }

                var suggestion = availableTables.FirstOrDefault();

                model.SuggestedTableId = suggestion?.Id;

                model.SuggestedTableDescription = suggestion is null
                    ? null
                    : $"Mesa {suggestion.Number} · capacidad {suggestion.Capacity}";

                model.TableId = suggestion?.Id;
            }
            catch (ArgumentOutOfRangeException)
            {
                model.AvailableTables = [];
                model.SuggestedTableId = null;
                model.SuggestedTableDescription = null;
            }
        }

        private static ReservationListItemViewModel
            ToListItemViewModel(
                Reservation reservation,
                IReadOnlyDictionary<int, Table> tables)
        {
            var tableNumber =
                tables.TryGetValue(reservation.TableId, out var table)
                    ? table.Number
                    : reservation.TableId;

            return new ReservationListItemViewModel
            {
                Id = reservation.Id,
                CustomerName = reservation.CustomerName,
                StartAt = reservation.StartAt,
                PartySize = reservation.PartySize,
                DurationMinutes = reservation.DurationMinutes,
                TableNumber = tableNumber,
                Status = GetStatusLabel(reservation.Status)
            };
        }

        private static string GetStatusLabel(
            ReservationStatus status)
        {
            return status switch
            {
                ReservationStatus.Pending => "Pendiente",
                ReservationStatus.Confirmed => "Confirmada",
                ReservationStatus.Completed => "Completada",
                ReservationStatus.Cancelled => "Cancelada",
                _ => "Desconocido"
            };
        }

        private static bool IsReservationValidationException(
            Exception exception)
        {
            return exception is InvalidOperationException
                or ArgumentException
                or KeyNotFoundException;
        }
    }
}
