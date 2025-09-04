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

            //var builder = WebApplication.CreateBuilder(args);
            //var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");

            //app.Run();
            #endregion

        }
    }
}
