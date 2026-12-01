var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();


var app = builder.Build();


//GET /health
app.MapGet("/health", () => Results.Ok(new
{
    Services = "ProductService",
    Status = "Running"
    //
}) );

app.Run();

//GET products

//GET products/1

//POST /products


