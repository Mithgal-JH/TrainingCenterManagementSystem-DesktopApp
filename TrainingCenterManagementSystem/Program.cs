using Microsoft.Extensions.Configuration;
using TrainingCenterManagementSystem.Database;

namespace TrainingCenterManagementSystem
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            IConfiguration configuration = new ConfigurationBuilder()
                .AddUserSecrets(typeof(Program).Assembly, optional: true)
                .AddEnvironmentVariables()
                .Build();

            string? connectionString = configuration.GetConnectionString("TrainingCenter");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Configure ConnectionStrings:TrainingCenter using .NET User Secrets or an environment variable.");
            }

            using (TrainingCenterDbContext context = new TrainingCenterDbContext(connectionString))
            {
                DatabaseSeeder.Seed(
                    context,
                    configuration["InitialSecretary:Username"],
                    configuration["InitialSecretary:Password"]);
                Application.Run(new LoginForm(
                    context,
                    configuration["Authentication:AdminUsername"],
                    configuration["Authentication:AdminPassword"]));
            }
        }
    }
}