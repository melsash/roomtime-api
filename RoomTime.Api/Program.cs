using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
    
        var key = builder.Configuration["Jwt:Key"];
        if (!string.IsNullOrWhiteSpace(key))
        {
            options.RequireHttpsMetadata = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
            };
        }
      
    });

builder.Services.AddAuthorization();


builder.Services.AddOpenApi(o =>
{
    o.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

var app = builder.Build();

app.MapOpenApi().AllowAnonymous();                   
app.MapScalarApiReference("/docs").AllowAnonymous(); 

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();


var api = app.MapGroup("/api").WithOpenApi();

api.MapGroup("/testdocs")
   .WithTags("DocsTest")
   .MapGet("/hello", () => Results.Ok(new { message = "Hello from Scalar docs!" }))
   .WithSummary("Example of a visible endpoint")
   .AllowAnonymous();



app.Run();

