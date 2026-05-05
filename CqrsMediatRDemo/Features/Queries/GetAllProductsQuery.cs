using MediatR;
using CqrsMediatRDemo.Domain;
using System.Collections.Generic;

namespace CqrsMediatRDemo.Features.Queries;

public record GetAllProductsQuery() : IRequest<List<Product>>;
