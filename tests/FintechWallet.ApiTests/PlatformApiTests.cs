using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FintechWallet.Application.DTOs;
using FluentAssertions;

namespace FintechWallet.ApiTests;

public class PlatformApiTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Status_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/system/status");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("/api/wallets")]
    [InlineData("/api/transactions")]
    [InlineData("/api/notifications")]
    [InlineData("/api/support-tickets")]
    [InlineData("/api/admin/dashboard")]
    [InlineData("/api/reports/summary")]
    [InlineData("/api/users/me")]
    public async Task ProtectedEndpoints_RejectAnonymousUsers(string url)
    {
        var response = await _client.GetAsync(url);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Register_ThenLogin_ReturnsTokens()
    {
        var email = $"{Guid.NewGuid():N}@mail.com";
        await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, "Password1!", "Test", "User", "123"));
        var login = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, "Password1!", "Chrome"));
        login.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await login.Content.ReadAsStringAsync();
        body.Should().Contain("accessToken");
    }

    [Theory]
    [InlineData("", "Password1!", HttpStatusCode.BadRequest)]
    [InlineData("bad-mail", "Password1!", HttpStatusCode.BadRequest)]
    [InlineData("test@test.com", "short", HttpStatusCode.BadRequest)]
    public async Task Register_ValidationMatrix(string email, string password, HttpStatusCode expectedStatus)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest(email, password, "Test", "User", "123"));
        response.StatusCode.Should().Be(expectedStatus);
    }

    [Theory]
    [InlineData("customer@fintechwallet.local", "Customer123!", HttpStatusCode.OK)]
    [InlineData("customer@fintechwallet.local", "WrongPassword!", HttpStatusCode.OK)]
    [InlineData("missing@fintechwallet.local", "Customer123!", HttpStatusCode.OK)]
    public async Task Login_RespondsConsistently(string email, string password, HttpStatusCode expectedStatus)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password, "Chrome"));
        response.StatusCode.Should().Be(expectedStatus);
    }

    [Fact]
    public async Task Customer_CanFetchWallets()
    {
        await AuthenticateAsCustomerAsync();
        var response = await _client.GetAsync("/api/wallets");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(100)]
    [InlineData(250)]
    [InlineData(500)]
    [InlineData(1000)]
    public async Task Deposit_AcceptsValidAmounts(decimal amount)
    {
        await AuthenticateAsCustomerAsync();
        var wallets = await _client.GetFromJsonAsync<List<WalletDto>>("/api/wallets");
        var walletId = wallets!.First().Id;
        var response = await _client.PostAsJsonAsync("/api/transactions/deposit", new DepositRequest(walletId, amount, "API deposit", Guid.NewGuid().ToString("N")));
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(100000.5)]
    public async Task Deposit_RejectsInvalidAmounts(decimal amount)
    {
        await AuthenticateAsCustomerAsync();
        var wallets = await _client.GetFromJsonAsync<List<WalletDto>>("/api/wallets");
        var walletId = wallets!.First().Id;
        var response = await _client.PostAsJsonAsync("/api/transactions/deposit", new DepositRequest(walletId, amount, "API deposit", Guid.NewGuid().ToString("N")));
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("/api/notifications")]
    [InlineData("/api/support-tickets")]
    [InlineData("/api/transactions")]
    [InlineData("/api/users/me")]
    public async Task Customer_Token_UnlocksProtectedEndpoints(string url)
    {
        await AuthenticateAsCustomerAsync();
        var response = await _client.GetAsync(url);
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private async Task AuthenticateAsCustomerAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest("customer@fintechwallet.local", "Customer123!", "Chrome"));
        var payload = await response.Content.ReadFromJsonAsync<AuthEnvelope>();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", payload!.Data!.AccessToken);
    }

    private sealed class AuthEnvelope
    {
        public AuthPayload? Data { get; set; }
    }

    private sealed class AuthPayload
    {
        public string AccessToken { get; set; } = string.Empty;
    }
}
