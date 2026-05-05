using MediatR;
using CqrsMediatRDemo.Domain;
using CqrsMediatRDemo.Features.Queries;

namespace CqrsMediatRDemo.Features.Handlers;

public class GetProductByIdQueryHandler
    : IRequestHandler<GetProductByIdQuery, Product?>
{
    public Task<Product?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var product = ProductStore.Products
            .FirstOrDefault(p => p.Id == request.Id);

        return Task.FromResult(product);
    }
}