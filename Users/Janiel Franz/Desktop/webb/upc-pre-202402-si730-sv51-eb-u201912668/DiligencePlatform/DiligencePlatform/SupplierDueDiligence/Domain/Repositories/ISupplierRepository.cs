using DiligencePlatform.SupplierDueDiligence.Domain.Model.Aggregates;
using DiligencePlatform.Shared.Domain.Repositories;

namespace DiligencePlatform.SupplierDueDiligence.Domain.Repositories;

/// <summary>
/// Represents the supplier repository.
/// </summary>
/// <remarks>
/// This interface is used to define the contract for the supplier repository.
/// </remarks>
public interface ISupplierRepository : IBaseRepository<Supplier>
{
    /// <summary>
    /// Finds a supplier by business name.
    /// </summary>
    /// <param name="businessName">
    /// The business name to search for.
    /// </param>
    /// <returns>
    /// The supplier if found; otherwise, null.
    /// </returns>
    Task<Supplier?> FindByBusinessNameAsync(string businessName);

    /// <summary>
    /// Checks if a supplier with the specified business name exists.
    /// </summary>
    /// <param name="businessName">
    /// The business name to check for.
    /// </param>
    /// <returns>
    /// True if the supplier exists; otherwise, false.
    /// </returns>
    bool ExistsByBusinessName(string businessName);

    /// <summary>
    /// Finds a supplier by tax identification.
    /// </summary>
    /// <param name="taxId">
    /// The tax ID to search for.
    /// </param>
    /// <returns>
    /// The supplier if found; otherwise, null.
    /// </returns>
    Task<Supplier?> FindByTaxIdAsync(long taxId);

    /// <summary>
    /// Checks if a supplier with the specified tax ID exists.
    /// </summary>
    /// <param name="taxId">
    /// The tax ID to check for.
    /// </param>
    /// <returns>
    /// True if the supplier exists; otherwise, false.
    /// </returns>
    bool ExistsByTaxId(long taxId);
}