using System.Transactions;
using Dima.Api.Data;
using Microsoft.EntityFrameworkCore;
using Transaction = Dima.Core.Models.Transaction;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(x =>
{
    x.UseSqlServer(connectionString);
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(x =>
{
    x.CustomSchemaIds(n=>n.FullName);
});
builder.Services.AddTransient<Handler>();


var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/v1/transactions", 
    (Request request, Handler handler)
    => handler.Handle(request))
    .Produces<Response>();

app.Run();

public class Request
{
    public string Title { get; set; } 
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public int Type { get; set; } 
    public decimal Amount { get; set; }
    public int CategoryId { get; set; }
    public string UserId { get; set; } = string.Empty;
}

public class Response
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
}

public class Handler
{
    public Response Handle( Request request)
    {
        return new Response
        {
            Id = 4,
            Title = request.Title,
        };
    }
}


