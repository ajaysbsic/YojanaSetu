using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YojanaSetu.API.Contracts;
using YojanaSetu.Application.Features.Schemes.Dtos;
using YojanaSetu.Domain.Entities;
using YojanaSetu.Persistence;

namespace YojanaSetu.API.Endpoints;

public static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin").WithTags("Admin");

        group.MapPost("/bootstrap/{userId:guid}", async (Guid userId, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var hasAdmin = await dbContext.Users.AnyAsync(x => x.Role == "Admin", cancellationToken);
            if (hasAdmin)
            {
                return Results.BadRequest(new { message = "Admin already exists. Bootstrap is disabled." });
            }

            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
            if (user is null)
            {
                return Results.NotFound(new { message = "User not found." });
            }

            user.Role = "Admin";
            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(new { user.Id, user.PhoneNumber, user.Role });
        })
        .WithName("BootstrapAdmin")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/health", async (HttpContext httpContext, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var auth = await EnsureAdminAsync(httpContext, dbContext, cancellationToken);
            if (auth is not null)
            {
                return auth;
            }

            var now = DateTime.UtcNow;
            var staleThreshold = now.AddDays(-2);

            var sourceStatuses = await dbContext.SchemeSourceRecords
                .AsNoTracking()
                .GroupBy(x => x.Source)
                .Select(g => new
                {
                    Source = g.Key,
                    LastSyncedAt = g.Max(x => x.LastSyncedAt),
                    RecordCount = g.Count(),
                    PendingApprovals = g.Count(x => !x.IsVerified)
                })
                .OrderBy(x => x.Source)
                .ToListAsync(cancellationToken);

            var recentRuns = await dbContext.IngestionRunLogs
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .Take(50)
                .Select(x => new
                {
                    x.Source,
                    x.JobName,
                    x.IsSuccess,
                    x.FetchedCount,
                    x.InsertedCount,
                    x.UpdatedCount,
                    x.UnchangedCount,
                    x.SchemaChanged,
                    x.ContentDriftDetected,
                    x.FailureReason,
                    x.CreatedAt
                })
                .ToListAsync(cancellationToken);

            var crawlFailures = sourceStatuses
                .Where(x => x.LastSyncedAt < staleThreshold)
                .Select(x => new
                {
                    x.Source,
                    x.LastSyncedAt,
                    Reason = "No recent successful sync"
                })
                .ToList();

            var runFailures = recentRuns
                .Where(x => !x.IsSuccess)
                .Select(x => new
                {
                    x.Source,
                    LastSyncedAt = x.CreatedAt,
                    Reason = x.FailureReason ?? "Run failed"
                });

            var schemaAlerts = recentRuns
                .Where(x => x.SchemaChanged || x.ContentDriftDetected)
                .Select(x => new
                {
                    x.Source,
                    x.JobName,
                    x.CreatedAt,
                    x.SchemaChanged,
                    x.ContentDriftDetected
                })
                .ToList();

            var mergedFailures = crawlFailures
                .Concat(runFailures)
                .OrderByDescending(x => x.LastSyncedAt)
                .Take(30)
                .ToList();

            var pendingApprovals = await dbContext.SchemeSourceRecords.CountAsync(x => !x.IsVerified, cancellationToken);
            var totalSchemes = await dbContext.Schemes.CountAsync(cancellationToken);

            return Results.Ok(new
            {
                TotalSchemes = totalSchemes,
                PendingApprovals = pendingApprovals,
                CrawlFailures = mergedFailures,
                Sources = sourceStatuses,
                SchemaAlerts = schemaAlerts,
                RecentRuns = recentRuns.Take(20)
            });
        })
        .WithName("GetAdminIngestionHealth")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        group.MapGet("/pending-approvals", async (HttpContext httpContext, [FromQuery] int? take, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var auth = await EnsureAdminAsync(httpContext, dbContext, cancellationToken);
            if (auth is not null)
            {
                return auth;
            }

            var maxRows = take is > 0 and <= 200 ? take.Value : 50;

            var pending = await dbContext.SchemeSourceRecords
                .AsNoTracking()
                .Include(x => x.Scheme)
                .Where(x => !x.IsVerified)
                .OrderByDescending(x => x.LastSyncedAt)
                .Take(maxRows)
                .Select(x => new
                {
                    SourceRecordId = x.Id,
                    x.Source,
                    x.SourceUrl,
                    x.RawCategory,
                    x.RawState,
                    x.RawMinistry,
                    x.LastSyncedAt,
                    Scheme = new
                    {
                        x.SchemeId,
                        x.Scheme.NameEnglish,
                        x.Scheme.Category,
                        x.Scheme.State,
                        x.Scheme.Ministry
                    }
                })
                .ToListAsync(cancellationToken);

            return Results.Ok(pending);
        })
        .WithName("GetPendingApprovals")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        group.MapPost("/schemes", async (HttpContext httpContext, [FromBody] AdminUpsertSchemeRequest request, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var auth = await EnsureAdminAsync(httpContext, dbContext, cancellationToken);
            if (auth is not null)
            {
                return auth;
            }

            var now = DateTime.UtcNow;
            var scheme = new Scheme
            {
                Id = Guid.NewGuid(),
                NameEnglish = request.NameEnglish.Trim(),
                NameHindi = request.NameHindi,
                DescriptionEnglish = request.DescriptionEnglish,
                DescriptionHindi = request.DescriptionHindi,
                BenefitsEnglish = request.BenefitsEnglish,
                BenefitsHindi = request.BenefitsHindi,
                EligibilityEnglish = request.EligibilityEnglish,
                EligibilityHindi = request.EligibilityHindi,
                Ministry = request.Ministry,
                MinAge = request.MinAge,
                MaxAge = request.MaxAge,
                MinIncome = request.MinIncome,
                MaxIncome = request.MaxIncome,
                Gender = request.Gender,
                Category = request.Category,
                IsFarmer = request.IsFarmer,
                IsStudent = request.IsStudent,
                IsDisabled = request.IsDisabled,
                IsBusinessOwner = request.IsBusinessOwner,
                State = request.State,
                ApplyUrl = request.ApplyUrl,
                LastSyncedAt = now,
                CreatedAt = now
            };

            scheme.SourceRecords.Add(new SchemeSourceRecord
            {
                Id = Guid.NewGuid(),
                SchemeId = scheme.Id,
                Source = "admin-manual",
                SourceUrl = string.IsNullOrWhiteSpace(request.ApplyUrl) ? $"manual://{scheme.Id}" : request.ApplyUrl,
                RawCategory = request.Category,
                RawState = request.State,
                RawMinistry = request.Ministry,
                LastSyncedAt = now,
                IsVerified = true,
                CreatedAt = now
            });

            dbContext.Schemes.Add(scheme);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(ToSchemeDto(scheme));
        })
        .WithName("AdminCreateScheme")
        .Produces<SchemeDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/schemes/{id:guid}", async (HttpContext httpContext, Guid id, [FromBody] AdminUpsertSchemeRequest request, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var auth = await EnsureAdminAsync(httpContext, dbContext, cancellationToken);
            if (auth is not null)
            {
                return auth;
            }

            var scheme = await dbContext.Schemes.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (scheme is null)
            {
                return Results.NotFound(new { message = "Scheme not found." });
            }

            scheme.NameEnglish = request.NameEnglish.Trim();
            scheme.NameHindi = request.NameHindi;
            scheme.DescriptionEnglish = request.DescriptionEnglish;
            scheme.DescriptionHindi = request.DescriptionHindi;
            scheme.BenefitsEnglish = request.BenefitsEnglish;
            scheme.BenefitsHindi = request.BenefitsHindi;
            scheme.EligibilityEnglish = request.EligibilityEnglish;
            scheme.EligibilityHindi = request.EligibilityHindi;
            scheme.Ministry = request.Ministry;
            scheme.MinAge = request.MinAge;
            scheme.MaxAge = request.MaxAge;
            scheme.MinIncome = request.MinIncome;
            scheme.MaxIncome = request.MaxIncome;
            scheme.Gender = request.Gender;
            scheme.Category = request.Category;
            scheme.IsFarmer = request.IsFarmer;
            scheme.IsStudent = request.IsStudent;
            scheme.IsDisabled = request.IsDisabled;
            scheme.IsBusinessOwner = request.IsBusinessOwner;
            scheme.State = request.State;
            scheme.ApplyUrl = request.ApplyUrl;
            scheme.LastSyncedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Ok(ToSchemeDto(scheme));
        })
        .WithName("AdminUpdateScheme")
        .Produces<SchemeDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        group.MapPost("/schemes/{id:guid}/approve", async (HttpContext httpContext, Guid id, [FromBody] AdminApproveSchemeRequest request, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var auth = await EnsureAdminAsync(httpContext, dbContext, cancellationToken);
            if (auth is not null)
            {
                return auth;
            }

            var scheme = await dbContext.Schemes
                .Include(x => x.SourceRecords)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            if (scheme is null)
            {
                return Results.NotFound(new { message = "Scheme not found." });
            }

            if (request.VerifyAllSources)
            {
                foreach (var source in scheme.SourceRecords)
                {
                    source.IsVerified = true;
                    source.LastSyncedAt = DateTime.UtcNow;
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            return Results.Ok(new { SchemeId = id, Approved = true, SourceCount = scheme.SourceRecords.Count });
        })
        .WithName("AdminApproveScheme")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        group.MapPut("/source-records/{sourceRecordId:guid}/correct", async (HttpContext httpContext, Guid sourceRecordId, [FromBody] AdminCorrectSourceRecordRequest request, ApplicationDbContext dbContext, CancellationToken cancellationToken) =>
        {
            var auth = await EnsureAdminAsync(httpContext, dbContext, cancellationToken);
            if (auth is not null)
            {
                return auth;
            }

            var sourceRecord = await dbContext.SchemeSourceRecords.FirstOrDefaultAsync(x => x.Id == sourceRecordId, cancellationToken);
            if (sourceRecord is null)
            {
                return Results.NotFound(new { message = "Source record not found." });
            }

            if (request.RawCategory is not null)
            {
                sourceRecord.RawCategory = request.RawCategory;
            }

            if (request.RawState is not null)
            {
                sourceRecord.RawState = request.RawState;
            }

            if (request.RawMinistry is not null)
            {
                sourceRecord.RawMinistry = request.RawMinistry;
            }

            if (request.IsVerified.HasValue)
            {
                sourceRecord.IsVerified = request.IsVerified.Value;
            }

            sourceRecord.LastSyncedAt = DateTime.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);

            return Results.Ok(new
            {
                sourceRecord.Id,
                sourceRecord.Source,
                sourceRecord.RawCategory,
                sourceRecord.RawState,
                sourceRecord.RawMinistry,
                sourceRecord.IsVerified,
                sourceRecord.LastSyncedAt
            });
        })
        .WithName("AdminCorrectSourceRecord")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        return app;
    }

    private static async Task<IResult?> EnsureAdminAsync(HttpContext httpContext, ApplicationDbContext dbContext, CancellationToken cancellationToken)
    {
        if (!httpContext.Request.Headers.TryGetValue("x-admin-user-id", out var values)
            || !Guid.TryParse(values.FirstOrDefault(), out var adminUserId)
            || adminUserId == Guid.Empty)
        {
            return Results.Unauthorized();
        }

        var isAdmin = await dbContext.Users
            .AsNoTracking()
            .AnyAsync(x => x.Id == adminUserId && x.Role == "Admin", cancellationToken);

        return isAdmin ? null : Results.Forbid();
    }

    private static SchemeDto ToSchemeDto(Scheme scheme)
    {
        return new SchemeDto
        {
            Id = scheme.Id,
            NameEnglish = scheme.NameEnglish,
            NameHindi = scheme.NameHindi,
            DescriptionEnglish = scheme.DescriptionEnglish,
            DescriptionHindi = scheme.DescriptionHindi,
            BenefitsEnglish = scheme.BenefitsEnglish,
            BenefitsHindi = scheme.BenefitsHindi,
            EligibilityEnglish = scheme.EligibilityEnglish,
            EligibilityHindi = scheme.EligibilityHindi,
            Ministry = scheme.Ministry,
            MinAge = scheme.MinAge,
            MaxAge = scheme.MaxAge,
            MinIncome = scheme.MinIncome,
            MaxIncome = scheme.MaxIncome,
            Gender = scheme.Gender,
            Category = scheme.Category,
            IsFarmer = scheme.IsFarmer,
            IsStudent = scheme.IsStudent,
            IsDisabled = scheme.IsDisabled,
            IsBusinessOwner = scheme.IsBusinessOwner,
            State = scheme.State,
            ApplyUrl = scheme.ApplyUrl,
            CreatedAt = scheme.CreatedAt,
            LastSyncedAt = scheme.LastSyncedAt
        };
    }
}