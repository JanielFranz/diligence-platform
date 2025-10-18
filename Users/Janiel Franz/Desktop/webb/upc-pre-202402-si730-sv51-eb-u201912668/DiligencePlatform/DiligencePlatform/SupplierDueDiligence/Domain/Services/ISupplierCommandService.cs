using DiligencePlatform.SupplierDueDiligence.Domain.Model.Aggregates;
using DiligencePlatform.SupplierDueDiligence.Domain.Model.Commands;

namespace DiligencePlatform.SupplierDueDiligence.Domain.Services;

/// <summary>
/// Supplier command service
/// </summary>
/// <remarks>
/// This service is responsible for handling supplier commands
/// </remarks>
public interface ISupplierCommandService
{
    /// <summary>
    /// Handle create supplier command
    /// </summary>
    /// <param name="command">
    /// The <see cref="CreateSupplierCommand"/> create supplier command containing supplier information
    /// </param>
    /// <returns>
    /// A task containing the created <see cref="Supplier"/>
    /// </returns>
    Task<Supplier> Handle(CreateSupplierCommand command);
    
    /// <summary>
    /// Handle update supplier command
    /// </summary>
    /// <param name="command">
    /// The <see cref="UpdateSupplierCommand"/> update supplier command containing supplier information
    /// </param>
    /// <returns>
    /// A task containing the updated <see cref="Supplier"/>
    /// </returns>
    Task<Supplier> Handle(UpdateSupplierCommand command);
    
    /// <summary>
    /// Handle delete supplier command
    /// </summary>
    /// <param name="command">
    /// The <see cref="DeleteSupplierCommand"/> delete supplier command containing supplier id
    /// </param>
    /// <returns>
    /// A task representing the asynchronous operation
    /// </returns>
    Task Handle(DeleteSupplierCommand command);

    
    Task Handle(ScreenSupplierCommand command);
}
