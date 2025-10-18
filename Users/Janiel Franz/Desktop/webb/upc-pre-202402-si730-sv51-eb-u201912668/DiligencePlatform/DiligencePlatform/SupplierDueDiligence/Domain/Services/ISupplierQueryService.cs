using DiligencePlatform.SupplierDueDiligence.Domain.Model.Aggregates;
using DiligencePlatform.SupplierDueDiligence.Domain.Model.Queries;

namespace DiligencePlatform.SupplierDueDiligence.Domain.Services;

/// <summary>
/// Supplier query service 
/// </summary>
/// <remarks>
/// This service is responsible for handling supplier queries
/// </remarks>
public interface ISupplierQueryService
{
    /// <summary>
    /// Handle get supplier by id query 
    /// </summary>
    /// <param name="query">
    /// The <see cref="GetSupplierByIdQuery"/> query containing supplier id
    /// </param>
    /// <returns>
    /// A task containing the <see cref="Supplier"/> supplier if found, otherwise null
    /// </returns>
    Task<Supplier?> Handle(GetSupplierByIdQuery query);
    
    /// <summary>
    /// Handle get all suppliers query 
    /// </summary>
    /// <param name="query">
    /// The <see cref="GetAllSuppliersQuery"/> query
    /// </param>
    /// <returns>
    /// A task containing the list of <see cref="Supplier"/> suppliers
    /// </returns>
    Task<IEnumerable<Supplier>> Handle(GetAllSuppliersQuery query);
}