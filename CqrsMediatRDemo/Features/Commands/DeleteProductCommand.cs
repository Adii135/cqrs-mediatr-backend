using MediatR;

namespace CqrsMediatRDemo.Features.Commands;

public record DeleteProductCommand(int Id) : IRequest<bool>;