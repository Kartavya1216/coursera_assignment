using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (Exception)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("{\"error\": \"Internal server error...\"}");
    }
});

app.Use(async (context, next) =>
{
    string authHeader = context.Request.Headers["Authorization"];
    
    if (authHeader == "Bearer token")
    {
        await next(context);
    }
    else
    {
        context.Response.StatusCode = 401;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("{\"error\": \"Unauthorized access... Invalid token...\"}");
    }
});

app.Use(async (context, next) =>
{
    string method = context.Request.Method;
    string path = context.Request.Path;
    
    await next(context);
    
    int status = context.Response.StatusCode;
    Console.WriteLine("log: " + method + " " + path + " return " + status);
});

app.MapControllers();

app.Run();