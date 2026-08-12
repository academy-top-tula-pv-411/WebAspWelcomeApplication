using WebAspWelcomeApplication;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//Examples.AspWelcome(app);

app.Run(async context =>
{
    var response = context.Response;
    var request = context.Request;

    Employee? employee = null;

    if (request.Path == "/api/employee")
    {
        string message = "Incorrect Info";
        try
        {
            employee = await request.ReadFromJsonAsync<Employee>();
            if (employee is not null)
                //employee.Id = Guid.NewGuid().ToString();
                message = $"Name: {employee.Name}, Age: {employee.Age}";
            
        }
        catch { }
        await response.WriteAsJsonAsync(new { text = message });
    }
    else
    {
        response.ContentType = "text/html; charset=utf-8";
        await response.SendFileAsync("employee.html");
    }
});

app.Run();
