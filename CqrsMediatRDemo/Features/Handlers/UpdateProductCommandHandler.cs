using MediatR;
using CqrsMediatRDemo.Domain;
using CqrsMediatRDemo.Features.Commands;
using System.Linq;

namespace CqrsMediatRDemo.Features.Handlers;

public class UpdateProductCommandHandler
    : IRequestHandler<UpdateProductCommand, bool>
{
    public Task<bool> Handle(
        UpdateProductCommand request,
        CancellationToken cancellationToken)
    {
        var product = ProductStore.Products
            .FirstOrDefault(p => p.Id == request.Id);

        if (product == null)
            return Task.FromResult(false);

        product.Name = request.Name;
        product.Price = request.Price;

        return Task.FromResult(true);
    }
}
