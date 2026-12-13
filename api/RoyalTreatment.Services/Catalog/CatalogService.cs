using Microsoft.Extensions.Options;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Options;
using RoyalTreatment.Core.Time;

namespace RoyalTreatment.Services.Catalog;

public sealed class CatalogService(IServiceRepository services, IOptions<BookingOptions> options) : ICatalogService
{
    /// <summary>Tab order on the Services page. Unknown categories are appended.</summary>
    private static readonly string[] CategoryOrder =
        ["Consultations", "Facials", "Light Therapy", "Advanced Treatments", "Chemical Peels", "Add-Ons"];

    public async Task<CatalogResponse> GetCatalogAsync(CancellationToken ct = default)
    {
        var active = await services.GetActiveAsync(ct);
        var present = active.Select(s => s.Category).Distinct().ToList();
        var categories = CategoryOrder.Where(present.Contains).Concat(present.Except(CategoryOrder)).ToList();
        return new CatalogResponse(categories, active.Select(ToDto).ToList());
    }

    public async Task<ServiceSelection> ResolveAsync(int serviceId, IReadOnlyCollection<int>? addOnIds, CancellationToken ct = default)
    {
        addOnIds ??= [];
        var errors = new Dictionary<string, string>();

        if (serviceId <= 0) errors["serviceId"] = "Choose a treatment.";
        if (addOnIds.Count != addOnIds.Distinct().Count()) errors["addOnIds"] = "An add-on was selected twice.";
        if (addOnIds.Count > options.Value.MaxAddOns) errors["addOnIds"] = $"Choose up to {options.Value.MaxAddOns} add-ons.";
        if (addOnIds.Contains(serviceId)) errors["addOnIds"] = "The main treatment can't also be an add-on.";
        if (errors.Count > 0) throw BookingException.Validation(errors);

        var ids = addOnIds.Append(serviceId).Distinct().ToList();
        var found = (await services.GetByIdsAsync(ids, ct)).ToDictionary(s => s.Id);

        if (!found.TryGetValue(serviceId, out var main) || !main.IsActive)
            throw BookingException.Rule(ErrorCodes.ServiceUnavailable, "That treatment isn't available to book online right now.");
        if (main.IsAddOn)
            throw BookingException.Validation("serviceId", "Add-ons have to be booked together with a treatment.");

        var items = new List<SelectedService> { ToSelected(main) };
        foreach (var id in addOnIds)
        {
            if (!found.TryGetValue(id, out var addOn) || !addOn.IsActive)
                throw BookingException.Rule(ErrorCodes.ServiceUnavailable, "One of the add-ons isn't available right now.");
            if (!addOn.IsAddOn)
                throw BookingException.Validation("addOnIds", $"{addOn.Name} is a treatment, not an add-on.");
            items.Add(ToSelected(addOn));
        }

        return new ServiceSelection(
            items,
            items.Sum(i => i.DurationMinutes),
            items.Sum(i => i.PriceCents),
            items.Any(i => i.PriceFrom));
    }

    internal static ServiceDto ToDto(Service s) => new(
        s.Id, s.Name, s.Category, s.Description,
        s.DurationMinutes, Labels.Duration(s.DurationMinutes),
        s.PriceCents, s.PriceFrom, Labels.Price(s.PriceCents, s.PriceFrom),
        s.IsAddOn, s.IsFeatured);

    private static SelectedService ToSelected(Service s) =>
        new(s.Id, s.Name, s.DurationMinutes, s.PriceCents, s.PriceFrom, s.IsAddOn);
}
