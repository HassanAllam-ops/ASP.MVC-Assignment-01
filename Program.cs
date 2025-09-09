using Microsoft.AspNetCore.Builder;

namespace ASP.MVC_Assignment_01
{
    public class Program
    {
        public static void Main(string[] args)
        {

            #region Notes

            #region .Net
            /*
                1 - By (.Net) we czn build a lot of palatforms like
            " Console Applications, Web Applications, Mobile Applications, Desktop Applications, Cloud Applications, Gaming Applications etc."
                2 - .Net is a framework and also a runtime.
                3 - Many languages are supported by .Net like "C#, F#"
                4 - .Net is developed by Microsoft.
             
             */
            #endregion

            #region ASP.Net , Blazor
            /*
             1 - ASP.Net
                 1.1 ASP.NET Core Web App (Model-View-Controller)
                 1.2 ASP.NET Core Razor Pages (Alternative to MVC Used For Small Projects)
                 1.3 ASP.NET Core Web API (For Creating APIs)

             2 - Blazor
                 2.1 Blazor Server App (Runs on Server)
                 2.2 Blazor WebAssembly App (Runs on Client)
            */
            #endregion

            #region Protocols
            #region HTTP Protocol
            /*
                 1 - HTTP is a protocol used for communication between client and server.
                 2 - There are two types of HTTP protocols
                     2.1 - HTTP/1.1
                     2.2 - HTTP/2
                 3 - HTTPS is a secure version of HTTP.
             */
            #endregion

            #region FTP Protocol
            /*
                 1 - FTP is a protocol used for transferring files between client and server.
            */
            #endregion

            #region TCP Protocol
            /*
                 1 - TCP is a protocol used for communication between client and server.
                 2 - TCP is a connection-oriented protocol.
            */
            #endregion
            #endregion

            #region URL
            /*
                 1 - URL is a uniform resource locator.
                 2 - URL is used to locate a resource on the internet.
                 3 - URL is made up of several parts.
                     3.1 - Protocol
                     3.2 - Domain Name
                     3.3 - Port Number
                     3.4 - Path
                     3.5 - Query String
                     3.6 - Fragment
             */
            #endregion

            #region HTTP
            /*
            1 - HTTP Masseges: 
                1.1 : HTTP Request
                1.2 : HTTP Response 
            */
            #endregion

            #region Hosting Model
            /*
               1 - In Proccess Hosting (Recommended)
                   Internet => ASP.Net Core Model => IISHttpServer => Application Code
             
               2 - Out - OF - Process Hosting
                   Internet => ASP.Net Core Model => Kestrel => Application Code 
            */
            #endregion



            #endregion

            #region Program
            //// We have two template to create the project : 
            //// 1 - ASP.Net Core Empty
            //// 2 - ASP.Net Core Web App (Model - View - Controller)

            var builder = WebApplication.CreateBuilder(args);

            #region ConfigureServices 
            builder.Services.AddControllersWithViews(); 
            #endregion

            var app = builder.Build();

            #region Configure
            if (app.Environment.IsDevelopment())
            {
                // use for see the error in the browser
                app.UseDeveloperExceptionPage();
            }
            app.UseRouting();
            app.UseStaticFiles(); // to access the static files like (css, js, images, etc.)

            app.MapGet("/" , async context =>
            {
                await context.Response.WriteAsync("Hello World!");
            });

            // we can access the controller by using the url : http://localhost:5000/Movies/Index

            //app.MapAreaControllerRoute(
            //    name: "Default",
            //    areaName: "Movies", 
            //    pattern: "{controller=Movies}/{action=Index}/{Id :int?}"
            //// defaults : new { controller = "Movies", action = "Index" },
            ////constraints: new { Id = @"\d{2}" } // Id must be a number and two digits
            //);

            app.MapAreaControllerRoute(
               name: "Default",
               areaName: "Home",
               pattern: "{controller=Home}/{action=Index}/{Id :int?}"
               );

            //app.MapGet("/Index", () => "Hello Index!");

            #region Segment Variable
           //app.MapGet("/{name}", async context =>
           //{
           //    var Name = context.GetRouteValue("name");
           //    await context.Response.WriteAsync($"Hello {Name}!");
           //});
            #endregion

            #region Segment Mixed
           //app.MapGet("/X{name}", async context =>
           //{
           //    await context.Response.WriteAsync($"Hello {context.Request.RouteValues["name"]}!");
           //});
            #endregion
            #endregion

            #region Modele Binding
           // is a process that maps data from HTTP requests to action method parameters in ASP.NET Core MVC and Web API.
           // Modle data can be :

           // 1 - Simple Data (int, string, bool, etc.)
           // 2 - Complex Data (Classes, Structs, etc.)
           // 3 - Mixed Data (Combination of Simple and Complex Types)
           // 4 - Collections Data (Arrays, Lists, etc.)

           // Value Providers : [In Order]
           // 1 - Form Values (POST request body)
           // 2 - Route Values (URL segments)
           // 3 - Query String Parameters (URL query string)
           // 4 - request Body (for complex types in POST request)
           // 5 - request Headers

            #endregion

           app.Run();
            #endregion

        }
    }
}
