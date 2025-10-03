using AutoMapper.Execution;
using Microsoft.AspNetCore.Mvc;
using tentera.core.Lib;
using tentera.core.Mappings;
using tentera.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
.ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(ms => ms.Value?.Errors.Count > 0)
                .ToDictionary(
                    kvp => kvp.Key,
                    kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                );

            var response = ResponseModel<object>.BadRequest(
                "Validation failed");
            
            response.Data = errors;

            return new BadRequestObjectResult(response);
        };
    });

builder.Services.AddOpenApi();

// ✅ Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRepositoryServices();

builder.Services.AddAutoMapper(typeof(MappingProfile));

try
{
    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        // ✅ Enable Swagger in development
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseGlobalExceptionHandler();
    app.MapControllers();
    app.Run();
}
catch (Exception ex)
{
    Console.WriteLine("Startup exception: " + ex);
    throw;
}
