using Microsoft.AspNetCore.Mvc;
using OnSoftware.Task3;

var builder = WebApplication.CreateBuilder(args);


var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

app.MapGet("/michaelvassilyevmvc_gmail_com", ([FromQuery] int x, [FromQuery] int y) => { return $"{Lcm(x, y)}"; });

app.Run();

static int Gcd(int a, int b)
{
    while (b != 0)
    {
        (a, b) = (b, a % b);
    }

    return Math.Abs(a);
}

static int Lcm(int a, int b)
{
    return Math.Abs(a * b) / Gcd(a, b);
}