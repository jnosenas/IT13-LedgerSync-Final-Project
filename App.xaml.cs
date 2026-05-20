using LedgerSync.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LedgerSync
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            InitializeDatabaseAsync();
        }

        private async void InitializeDatabaseAsync()
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await dbContext.Database.MigrateAsync();
                await DbSeeder.SeedAsync(dbContext);

                // Data patch: Unify Accounts Payable status
                await dbContext.Database.ExecuteSqlRawAsync("UPDATE AccountsPayables SET Status = 'Partial' WHERE Status = 'PartiallyPaid'");
            }
            catch (Exception ex)
            {
                File.WriteAllText(@"c:\ledgersync_error.txt", ex.ToString());
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage())
            {
                Title = "LedgerSync"
            };

#if WINDOWS
            window.MaximumWidth = 1920;
            window.MaximumHeight = 1080;
            window.Width = 1920;
            window.Height = 1080;
#endif

            return window;
        }
    }
}
