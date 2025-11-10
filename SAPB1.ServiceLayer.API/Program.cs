using SAPB1.ServiceLayer.API.Models;
using SAPB1.ServiceLayer.API.Services;
using SAPB1.ServiceLayer.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                       .Where(e => e.Value?.Errors.Count > 0)
                       .ToDictionary(
                           kvp => kvp.Key,
                           kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray() ?? Array.Empty<string>()
                       );

            throw new ValidationException(errors);
        };
    });

builder.Services.AddOpenApi();

builder.Services.Configure<ServiceLayerConfig>(builder.Configuration.GetSection("ServiceLayer"));

builder.Services.AddHttpClient<IServiceLayerClient, ServiceLayerClient>();

builder.Services.AddScoped<IBusinessPartnerService, BusinessPartnerService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>(); // GlobalExceptionHandlingMiddleware is now referenced correctly

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
