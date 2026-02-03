using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

internal class Program
{
    private static void Main(string[] args)
    {
        // 1. Create a Host Builder
        var builder = Host.CreateApplicationBuilder(args);

        // 2. Register services with AddScoped
        builder.Services.AddScoped<IPersonTask, PersonTask>();      // Infrastructure implementation
        builder.Services.AddScoped<IWeekendTask, PersonTask>();     // Same implementation, different interface
        builder.Services.AddScoped<PersonService>();                // Application service

        // 3. Build the host
        var host = builder.Build();

        // 4. Create a scope and resolve services
        using (var scope = host.Services.CreateScope())
        {
            var services = scope.ServiceProvider;

            // Resolve PersonService (DI automatically injects dependencies)
            var personService = services.GetRequiredService<PersonService>();

            // Create Person instance
            var person = new Person("Huy", "Thai");

            // Use the service
            personService.SayMyName(person);
            personService.Sleep();
        }
    }
}