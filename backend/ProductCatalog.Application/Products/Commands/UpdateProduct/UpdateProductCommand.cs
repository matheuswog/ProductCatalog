using MediatR;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    int Stock,
    string? Category
) : IRequest<Product>;
