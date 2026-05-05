using MediatR;

namespace CqrsMediatRDemo.Features.Commands;

public record CreateProductCommand(
    string Name,
    decimal Price
) : IRequest<int>;
