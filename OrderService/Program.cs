using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

var app = builder.Build();

// var products = new List<products>
// {
//     new(1, "Teclado", 10.0, 10)
// };

//