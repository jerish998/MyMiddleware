using MyMiddleware.CustomMidlleware ;

var builder = WebApplication.CreateBuilder(args);

//Register MyMiddleware as a transient service
builder.Services.AddTransient<CustomMiddleware>();

var app = builder.Build();

// Use MyMiddleware in the request pipeline


//middleware 1 
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Hello from the main request handler!\n\n");
    await next();
});

//middleware 2
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("Second middleware hits!!!!!!!\n\n");
    await next();
});

//middleware 3 custom aded 
//app.UseMiddleware<CustomMiddleware>();

//using extension method in middleware 3 same output will get 
app.UseCustomMiddleware();

//conventional m,iddleware 
app.UseMyMiddleware();

app.Run(async (context) => { 
await context.Response.WriteAsync("Terminal middleware ends\n\n");
});

app.Run();
