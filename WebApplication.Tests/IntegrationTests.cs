using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Text.Json;
using WebApplication.Models;

namespace WebApplication.Tests;

public class OperationControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public OperationControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    [Theory]
    [InlineData(OperationType.ADD, 5, 3, 8)]
    [InlineData(OperationType.SUBTRACT, 10, 4, 6)]
    [InlineData(OperationType.MULTIPLY, 7, 6, 42)]
    public async Task Get_ValidOperation_ReturnsSuccessWithCorrectResult(OperationType operationType, decimal first, decimal second, decimal expected)
    {
        // Act
        var response = await _client.GetAsync($"/Operation?operationType={operationType}&firstOperand={first}&secondOperand={second}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var operationResponse = JsonSerializer.Deserialize<OperationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(operationResponse);
        Assert.True(operationResponse.Success);
        Assert.NotNull(operationResponse.Data);
        Assert.Equal(expected, operationResponse.Data.Result);
        Assert.Null(operationResponse.Error);
    }

    [Theory]
    [InlineData("ADD", 0, 0, 0)]
    [InlineData("SUBTRACT", -5, -3, -2)]
    [InlineData("MULTIPLY", 2.5, 4, 10)]
    public async Task Get_EdgeCases_ReturnsCorrectResults(string operationType, decimal first, decimal second, decimal expected)
    {
        // Act
        var response = await _client.GetAsync($"/Operation?operationType={operationType}&firstOperand={first}&secondOperand={second}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var operationResponse = JsonSerializer.Deserialize<OperationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(operationResponse);
        Assert.True(operationResponse.Success);
        Assert.NotNull(operationResponse.Data);
        Assert.Equal(expected, operationResponse.Data.Result);
    }

    [Fact]
    public async Task Get_MissingOperationType_UsesDefaultEnumValue()
    {
        // When operationType is missing, it defaults to the first enum value (ADD)
        // Act
        var response = await _client.GetAsync("/Operation?firstOperand=5&secondOperand=3");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var operationResponse = JsonSerializer.Deserialize<OperationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(operationResponse);
        Assert.True(operationResponse.Success);
        Assert.NotNull(operationResponse.Data);
        Assert.Equal(8, operationResponse.Data.Result); // 5 + 3 = 8 (default ADD operation)
    }

    [Fact]
    public async Task Get_InvalidOperationType_ReturnsBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/Operation?operationType=INVALID&firstOperand=5&secondOperand=3");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_LargeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        decimal first = 999999999999.99m;
        decimal second = 0.01m;

        // Act
        var response = await _client.GetAsync($"/Operation?operationType=ADD&firstOperand={first}&secondOperand={second}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var operationResponse = JsonSerializer.Deserialize<OperationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(operationResponse);
        Assert.True(operationResponse.Success);
        Assert.NotNull(operationResponse.Data);
        Assert.Equal(1000000000000.00m, operationResponse.Data.Result);
    }

    [Fact]
    public async Task Get_MissingOperands_UsesDefaultValues()
    {
        // When operands are missing, they default to 0
        // Act
        var response = await _client.GetAsync("/Operation?operationType=ADD");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var operationResponse = JsonSerializer.Deserialize<OperationResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(operationResponse);
        Assert.True(operationResponse.Success);
        Assert.NotNull(operationResponse.Data);
        Assert.Equal(0, operationResponse.Data.Result); // 0 + 0 = 0 (default values)
    }

    [Fact]
    public async Task Get_ContentTypeIsApplicationJson()
    {
        // Act
        var response = await _client.GetAsync("/Operation?operationType=ADD&firstOperand=5&secondOperand=3");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("application/json", response.Content.Headers.ContentType?.ToString());
    }
}