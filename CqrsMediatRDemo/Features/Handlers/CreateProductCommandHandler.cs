using MediatR;
using CqrsMediatRDemo.Features.Commands;
using CqrsMediatRDemo.Domain;

namespace CqrsMediatRDemo.Features.Handlers;

public class CreateProductCommandHandler
    : IRequestHandler<CreateProductCommand, int>
{
    public Task<int> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = ProductStore.Products.Count + 1,
            Name = request.Name,
            Price = request.Price
        };

        ProductStore.Products.Add(product);

        return Task.FromResult(product.Id);
    }
}