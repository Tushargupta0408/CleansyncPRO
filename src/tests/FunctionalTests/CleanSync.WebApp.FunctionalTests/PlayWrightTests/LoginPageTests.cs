using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;

namespace CleanSync.WebApp.FunctionalTests.PlaywrightTests
{
    public class LoginPageTests : IAsyncLifetime
    {
        private IPlaywright _playwright;
        private IBrowser _browser;

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true // Set to false if you want to see the browser
            });

            // OPTIONAL: Add a delay to slow down interactions if needed
            // await Task.Delay(2000);
        }

        public async Task DisposeAsync()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Fact]
        public async Task Login_ShouldShowError_WhenFieldsAreEmpty()
        {
            var context = await _browser.NewContextAsync();
            var page = await context.NewPageAsync();

            // 🔁 Update this URL if different in your app
            await page.GotoAsync("https://localhost:5001/Account/Login");

            // Submit the form with empty inputs
            await page.ClickAsync("button[type='submit']");

            // Find the validation error message (change selector if needed)
            var errorText = await page.InnerTextAsync(".validation-summary-errors");

            Assert.Contains("required", errorText, System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
