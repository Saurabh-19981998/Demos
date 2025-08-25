using Xunit;
using Microsoft.AspNetCore.Mvc.Testing; // The core package for integration tests
using System.Net; // For HttpStatusCode
using System.Net.Http.Json; // For ReadFromJsonAsync
using Microsoft.AspNetCore.Hosting; // To deserialize the response into our WeatherForecast model

// 1. Define your Custom WebApplicationFactory
// This class tells the test runner how to bootstrap (start up) your web application
// for testing. TProgram is the entry point of your web app (usually Program.cs).
public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    // We override ConfigureWebHost to customize the web host for our tests.
    // For this simple API, we don't need to change much, but this is where
    // you'd swap databases, inject mock services, or change config for tests.
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        // Example: If we had a database, we'd remove the app's database and add an in-memory SQLite one here:
        // builder.ConfigureServices(services => { ... });

        // Ensure the environment is set for consistent behavior (e.g., Development)
        builder.UseEnvironment("Development");
    }
}

// 2. Define your Test Class
// IClassFixture<CustomWebApplicationFactory<Program>> tells xUnit to:
// a) Create an instance of our CustomWebApplicationFactory once for all tests in this class.
// b) Provide it to the constructor of this test class.
public class WeatherForecastIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client; // This is what we'll use to make HTTP requests to our test API
    private readonly CustomWebApplicationFactory<Program> _factory; // The factory instance itself

    // Constructor: XUnit injects the factory instance here
    public WeatherForecastIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        // Create an HttpClient that targets our in-memory running web application.
        // This client simulates a browser or another API calling our app.
        _client = _factory.CreateClient();
    }

    // 3. Write your Integration Test Method
    // [Fact] marks this as a test method in XUnit
    [Fact]
    public async Task GetWeatherForecast_ReturnsSuccessAndCorrectContentType()
    {
        // Arrange
        // We've already arranged by setting up _client in the constructor.
        // No specific data setup needed for this simple GET endpoint.

        // Act
        // Send an HTTP GET request to the /WeatherForecast endpoint of our test API.
        var response = await _client.GetAsync("/WeatherForecast");

        // Assert
        // 1. Assert Status Code: Ensure the HTTP response was successful (200-299).
        response.EnsureSuccessStatusCode(); // Throws if not success (e.g., 404, 500)

        // 2. Assert Content Type: Ensure the response is JSON.
        Assert.Equal("application/json; charset=utf-8", response.Content.Headers.ContentType?.ToString());

        // 3. Assert Content Data: Deserialize the JSON and check its structure/values.
        // We expect a list of WeatherForecast objects.
        var forecasts = await response.Content.ReadFromJsonAsync<IEnumerable<WeatherForecast>>();

        Assert.NotNull(forecasts);
        Assert.NotEmpty(forecasts); // Ensure we got some forecasts back
        Assert.Equal(5, forecasts.Count()); // The API returns 5 forecasts
        // You could add more specific assertions, e.g., check individual properties
        // Assert.True(forecasts.All(f => f.TemperatureC >= -20 && f.TemperatureC <= 55));
    }

    [Fact]
    public async Task GetNonExistentEndpoint_ReturnsNotFound()
    {
        // Arrange (client already set up)

        // Act
        var response = await _client.GetAsync("/nonexistent-path");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode); // Expect HTTP 404
    }
}