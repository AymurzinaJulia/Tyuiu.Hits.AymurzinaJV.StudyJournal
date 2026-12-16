using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.EntityFrameworkCore;
using System;

namespace Client {
    public class Program {
        public static async Task Main(string[] args) {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>('#app');
            builder.RootComponents.Add<HeadOutlet>("head::after);

            var host = builder.Build();
            await host.RunAsync();
        }
    }
}
