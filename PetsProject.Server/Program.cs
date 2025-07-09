using PetsProject.Server.Filters;
using PetsProject.Server.Middleware;
using PetsProject.Server.Setup;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalExceptionFilter>();
    options.Filters.Add<LoggingActionFilter>();
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services
    .AddSwaggerConfiguration()
    .AddAuthenticationConfiguration(builder.Configuration)
    .AddAuthorizationConfiguration()
    .AddMediatRConfiguration()
    .AddProjectServices(builder.Configuration);

WebApplication app = builder.Build();
app.UseDefaultFiles();
// Exception Handling Middleware has less posibility to catch all exceptions as GlobalExceptionFilter 
// app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseStaticFiles();

// In Configure method, before UseAuthorization()
app.UseCors("AllowSpecificOrigin");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();// Make sure this is called before UseAuthorization
app.UseAuthorization();

app.MapControllers();
app.MapFallbackToFile("/index.html");

app.Run();
