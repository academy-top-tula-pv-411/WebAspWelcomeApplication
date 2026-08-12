using WebAspWelcomeApplication;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//Examples.AspWelcome(app);

app.Run(async context =>
{
    var response = context.Response;
    var request = context.Request;

    
        
});

app.Run();
