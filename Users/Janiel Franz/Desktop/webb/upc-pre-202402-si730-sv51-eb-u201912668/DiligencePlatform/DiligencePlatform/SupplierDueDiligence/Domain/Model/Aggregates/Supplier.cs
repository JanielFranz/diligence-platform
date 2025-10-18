using System.ComponentModel.DataAnnotations;
using DiligencePlatform.SupplierDueDiligence.Domain.Model.Commands;

namespace DiligencePlatform.SupplierDueDiligence.Domain.Model.Aggregates;

public class Supplier(string businessName, string commercialName, long taxId, string phoneNumber, string email, string website, string physicalAddress, string country, decimal annualRevenueUsd)
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Supplier"/> class.
    /// </summary>
    public Supplier() : this(string.Empty, string.Empty, 0, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, 0) {}
    
    public int Id { get; }
    
    public string BusinessName { get; private set; } = businessName;
    
    public string CommercialName { get; private set; } = commercialName;
    
    [StringLength(11)]
    public long TaxId { get; private set; } = taxId;
    
    public string PhoneNumber { get; private set; } = phoneNumber;
    
    [EmailAddress]
    public string Email { get; private set; } = email;
    
    [Url]
    public string Website { get; private set; } = website;
    
    public string PhysicalAddress { get; private set; } = physicalAddress;
    
    public string Country { get; private set; } = country;
    
    [DataType(DataType.Currency)]
    public decimal AnnualRevenueUsd { get; private set; } = annualRevenueUsd;
    
    public DateTime LastEditDate { get; private set; } = DateTime.UtcNow;
    
    public void UpdateLastEditDate()
    {
        LastEditDate = DateTime.UtcNow;
    }

    public Supplier(CreateSupplierCommand command) : this(
        command.BusinessName,
        command.CommercialName,
        command.TaxId,
        command.PhoneNumber,
        command.Email,
        command.Website,
        command.PhysicalAddress,
        command.Country,
        command.AnnualRevenueUsd)
    {  }
    
    public void UpdateSupplier(UpdateSupplierCommand command) 
    {
        BusinessName = command.BusinessName;
        CommercialName = command.CommercialName;
        TaxId = command.TaxId;
        PhoneNumber = command.PhoneNumber;
        Email = command.Email;
        Website = command.Website;
        PhysicalAddress = command.PhysicalAddress;
        Country = command.Country;
        AnnualRevenueUsd = command.AnnualRevenueUsd;
        UpdateLastEditDate();
    }

}