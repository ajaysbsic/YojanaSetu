using MediatR;

namespace YojanaSetu.Application.Features.Schemes.Queries.GetCategories;

public sealed class GetCategoriesQuery : IRequest<List<string>>
{
}
