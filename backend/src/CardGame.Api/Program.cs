using CardGame.Application.Abstractions;
using CardGame.Application.UseCases.Games.CreateGame;
using CardGame.Application.UseCases.Games.GetGameById;
using CardGame.Application.UseCases.Games.ListGames;
using CardGame.Domain.Services;
using CardGame.Infrastructure.Persistence;
using CardGame.Infrastructure.Repositories;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Controllers + consistent validation error envelopes.
builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var payload = new
            {
                error = new
                {
                    code = "VALIDATION_ERROR",
                    message = "Validation failed.",
                    traceId = context.HttpContext.TraceIdentifier
                }
            };
            return new BadRequestObjectResult(payload);
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Output caching for read endpoints.
builder.Services.AddOutputCache();

// Rate limiting per client IP.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("read", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 120,
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 0
        });
    });

    options.AddPolicy("write", context =>
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 20,
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 0
        });
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers["Retry-After"] = ((int)retryAfter.TotalSeconds).ToString();
        }

        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            error = new
            {
                code = "RATE_LIMITED",
                message = "Too many requests. Please retry later.",
                traceId = context.HttpContext.TraceIdentifier
            }
        }, cancellationToken: token);
    };
});

// Database.
builder.Services.AddDbContext<CardGameDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=cardgame.db"));

// Dependency injection.
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddSingleton<IDeckService, DeckService>();
builder.Services.AddSingleton<IScoringService, ScoringService>();
builder.Services.AddScoped<CreateGameHandler>();
builder.Services.AddScoped<GetGameByIdHandler>();
builder.Services.AddScoped<ListGamesHandler>();
builder.Services.AddTransient<CardGame.Api.Middleware.ExceptionHandlingMiddleware>();

// CORS for local frontend dev.
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("Frontend", p =>
        p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

var app = builder.Build();

// Respect proxy headers when deployed behind a load balancer.
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Custom exception middleware for consistent error envelopes.
app.UseMiddleware<CardGame.Api.Middleware.ExceptionHandlingMiddleware>();

app.UseCors("Frontend");

app.UseRateLimiter();

app.UseOutputCache();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
