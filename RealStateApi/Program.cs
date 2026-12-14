using Microsoft.AspNetCore.Mvc;
using RealStateApi.Extensions;
using RealStateApi.Middleware;
using RealStateApi.Services;
using RealStateApp.Core.Application;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Account;
using RealStateApp.Infrastructre.Shared;
using RealStateApp.Infrastructre.Shared.Services;
using RealStateApp.Infrastructure.Identity;
using RealStateApp.Infrastructure.Identity.Services;
using RealStateApp.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add(new ProducesAttribute("application/json"));
}).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressInferBindingSourcesForParameters = true;
    options.SuppressMapClientErrors = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddPersistenceInfrastructure(builder.Configuration);
builder.Services.AddTransient<IBaseAccountService, BaseAccountService>();
builder.Services.AddIdentityInfrastructureForWebApi(builder.Configuration);
builder.Services.AddSharedInfrastructure(builder.Configuration);
builder.Services.AddApplicationLayerForWebApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerExtension();
builder.Services.AddApiVersioningExtension();
builder.Services.AddAuthorization();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.WithOrigins("http://localhost:5173")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});



//builder.Services.AddIdentityInfrastructureForWebApi(builder.Configuration);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerExtensions(app);
}

using (var scope = app.Services.CreateScope())
{
    var containerClient = scope.ServiceProvider.GetRequiredService<IImageManagerService>();
    await containerClient.CreateContainersAsync();
}

await app.Services.RunIdentitySeeds();
await app.Services.RunSeeds();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("CorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseSession();
app.UseHealthChecks("/health");
app.MapControllers();

await app.RunAsync();
