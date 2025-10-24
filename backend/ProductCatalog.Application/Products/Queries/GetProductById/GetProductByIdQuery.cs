using MediatR;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<Product?>;
