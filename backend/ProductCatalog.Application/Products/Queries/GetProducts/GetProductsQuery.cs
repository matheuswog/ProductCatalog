using MediatR;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<IEnumerable<Product>>;
