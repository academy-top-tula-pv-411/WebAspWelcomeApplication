namespace WebAspWelcomeApplication
{
    static public class Examples
    {
        static public void AspWelcome(WebApplication app)
        {
            app.MapGet("/", () => "Hello World!");
            app.UseWelcomePage();
        }

        static public void WriteText(WebApplication app)
        {
            //app.Run(async (HttpContext context)
            //    =>
            //{
            //    var response = context.Response;

            //    response.Headers.ContentLanguage = "ru-RU";
            //    response.Headers.ContentType = "text/html; charset=utf-8";
            //    response.StatusCode = 200;

            //    await response.WriteAsync("<h1>Привет мир</h1>");
            //});
        }

        static public void MiddlewareLifeCycle(WebApplication app)
        {
            int value = 10;

            app.Run(async context =>
            {
                value *= 2;
                await context.Response.WriteAsync($"Value: {value}");
            });
        }

        static public void RequestHeaders(WebApplication app)
        {
            app.Run(async context =>
            {
                var request = context.Request;
                var response = context.Response;

                string text = "<table>";
                foreach (var header in request.Headers)
                    text += $"<tr><td>{header.Key}</td><td>{header.Value}</td></tr>";
                text += "</table>";

                await response.WriteAsync(text);
            });
        }

        static public void RequestPathQuerryString(WebApplication app)
        {
            app.Run(async context =>
            {
                var request = context.Request;
                var response = context.Response;

                var path = request.Path;
                var queryString = request.QueryString;

                response.Headers.ContentType = "text/html";

                string text = path.ToString() + "<br>";
                foreach (var queryPair in request.Query)
                    text += $"{queryPair.Key} = {queryPair.Value}<br>";

                await response.WriteAsync(text);
            });
        }

        static public void ResponseSendFile(WebApplication app)
        {
            app.Run(async context =>
            {

                context.Response.Headers.ContentDisposition = "attachment; filename=ada_copy.jpg";
                await context.Response.SendFileAsync(@"D:\ada.jpg");

                //context.Response.ContentType = "text/html; charset=utf-8";
                //await context.Response.SendFileAsync(@"index.html");
            });
        }

        static public void ReadingForms(WebApplication app)
        {
            app.Run(async context =>
            {
                var response = context.Response;
                var request = context.Request;

                response.ContentType = "text/html; charset=utf-8";

                if (request.Path != "/userinfo")
                {
                    await response.SendFileAsync("index.html");
                }

                else
                {
                    var form = request.Form;

                    string? name = form["name"];
                    string? age = form["age"];

                    string[]? langs = form["langs"];
                    string langsFull = "";
                    foreach (var lang in langs)
                        langsFull += $"{lang} ";

                    var married = (form["married"] == "on" ? "Married" : "Single");

                    await response.WriteAsync($"<p>Name: {name}</p>" +
                        $"<p>Age: {age}</p>" +
                        $"<p>Langs: {langsFull}</p>" +
                        $"<p>Married: {married}</p>");
                }
            });
        }

        static public void SendAsJson(WebApplication app)
        {
            app.Run(async context =>
            {
                var response = context.Response;
                var request = context.Request;

                if (request.Path == "/old")
                    response.Redirect("/new");
                if (request.Path == "/new")
                    await response.WriteAsync("New Page");
                else
                {
                    if (request.Path == "/employee")
                    {
                        Employee employee = new() { Name = "Bobby", Age = 27 };
                        await response.WriteAsJsonAsync(employee);
                    }
                    else
                        await response.WriteAsync("Other Page");
                }

            });
        }
    }

    
}
