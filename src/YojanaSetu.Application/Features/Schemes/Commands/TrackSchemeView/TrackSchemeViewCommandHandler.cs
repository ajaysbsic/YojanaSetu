using MediatR;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.Application.Common.Interfaces;
using YojanaSetu.Domain.Entities;

namespace YojanaSetu.Application.Features.Schemes.Commands.TrackSchemeView;

public sealed class TrackSchemeViewCommandHandler : IRequestHandler<TrackSchemeViewCommand>
{
    private readonly IApplicationDbContext _dbContext;

    public TrackSchemeViewCommandHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(TrackSchemeViewCommand request, CancellationToken cancellationToken)
    {
        var schemeExists = await _dbContext.Schemes.AnyAsync(x => x.Id == request.SchemeId, cancellationToken);
        if (!schemeExists)
        {
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var existing = await _dbContext.SchemeViews
            .FirstOrDefaultAsync(x => x.SchemeId == request.SchemeId && x.Date == today, cancellationToken);

        if (existing is null)
        {
            _dbContext.SchemeViews.Add(new SchemeView
            {
                Id = Guid.NewGuid(),
                SchemeId = request.SchemeId,
                Date = today,
                Count = 1,
                CreatedAt = DateTime.UtcNow
            });
        }
        else
        {
            existing.Count += 1;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
