using MediatR;
using CqrsMediatRDemo.Domain;
using CqrsMediatRDemo.Features.Queries;
using System.Collections.Generic;

namespace CqrsMediatRDemo.Features.Handlers;

public class GetAllProductsQueryHandler
    : IRequestHandler<GetAllProductsQuery, List<Product>>
{
    public Task<List<Product>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(ProductStore.Products);
    }
}