namespace DiligencePlatform.SupplierDueDiligence.Domain.Model.Commands;

public record CreateSupplierCommand(string BusinessName, string CommercialName, long TaxId
    , string PhoneNumber, string Email, string Website, string PhysicalAddress, string Country
    , decimal AnnualRevenueUsd);