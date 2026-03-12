using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Application.Features.Notifications.Dtos;

namespace YojanaSetu.Application.Features.Notifications.Queries.GetUserNotifications;

public sealed class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, List<UserNotificationDto>>
{
    private readonly IApplicationDbContext _dbContext;

    public GetUserNotificationsQueryHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<UserNotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserId == request.UserId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(request.Take)
            .Select(x => new UserNotificationDto
            {
                Id = x.Id,
                UserId = x.UserId,
                SchemeId = x.SchemeId,
                Type = x.Type,
                Title = x.Title,
                Message = x.Message,
                IsRead = x.IsRead,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}