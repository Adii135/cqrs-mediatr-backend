using MediatR;
using CqrsMediatRDemo.Domain;

namespace CqrsMediatRDemo.Features.Queries;

public record GetProductByIdQuery(int Id) : IRequest<Product?>;