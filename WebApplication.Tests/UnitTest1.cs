using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using WebApplication.Controllers;
using WebApplication.Models;
using WebApplication.Services;

namespace WebApplication.Tests;

public class OperationServiceTests
{
    private readonly OperationService _operationService;

    public OperationServiceTests()
    {
        _operationService = new OperationService();
    }

    [Theory]
    [InlineData(OperationType.ADD, 5, 3, 8)]
    [InlineData(OperationType.ADD, -5, 3, -2)]
    [InlineData(OperationType.ADD, 0, 0, 0)]
    [InlineData(OperationType.ADD, 10.5, 2.3, 12.8)]
    public void PerformOperation_Addition_ReturnsCorrectResult(OperationType operationType, decimal first, decimal second, decimal expected)
    {
        // Act
        var result = _operationService.PerformOperation(operationType, first, second);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(OperationType.SUBTRACT, 10, 3, 7)]
    [InlineData(OperationType.SUBTRACT, -5, 3, -8)]
    [InlineData(OperationType.SUBTRACT, 0, 5, -5)]
    [InlineData(OperationType.SUBTRACT, 15.7, 2.2, 13.5)]
    public void PerformOperation_Subtraction_ReturnsCorrectResult(OperationType operationType, decimal first, decimal second, decimal expected)
    {
        // Act
        var result = _operationService.PerformOperation(operationType, first, second);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(OperationType.MULTIPLY, 5, 3, 15)]
    [InlineData(OperationType.MULTIPLY, -5, 3, -15)]
    [InlineData(OperationType.MULTIPLY, 0, 100, 0)]
    [InlineData(OperationType.MULTIPLY, 2.5, 4, 10)]
    public void PerformOperation_Multiplication_ReturnsCorrectResult(OperationType operationType, decimal first, decimal second, decimal expected)
    {
        // Act
        var result = _operationService.PerformOperation(operationType, first, second);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void PerformOperation_UnsupportedOperationType_ThrowsArgumentException()
    {
        // Arrange
        var invalidOperationType = (OperationType)999;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            _operationService.PerformOperation(invalidOperationType, 5, 3));
        
        Assert.Contains("Unsupported operation type", exception.Message);
    }
}

public class OperationControllerTests
{
    private readonly Mock<ILogger<OperationController>> _mockLogger;
    private readonly Mock<IOperationService> _mockOperationService;
    private readonly OperationController _controller;

    public OperationControllerTests()
    {
        _mockLogger = new Mock<ILogger<OperationController>>();
        _mockOperationService = new Mock<IOperationService>();
        _controller = new OperationController(_mockLogger.Object, _mockOperationService.Object);
    }

    [Fact]
    public void Get_ValidOperation_ReturnsOkWithCorrectResponse()
    {
        // Arrange
        var operationType = OperationType.ADD;
        var firstOperand = 5m;
        var secondOperand = 3m;
        var expectedResult = 8m;

        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, firstOperand, secondOperand))
            .Returns(expectedResult);

        // Act
        var result = _controller.Get(operationType, firstOperand, secondOperand);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<OperationResponse>(okResult.Value);
        
        Assert.True(response.Success);
        Assert.NotNull(response.Data);
        Assert.Equal(expectedResult, response.Data.Result);
        Assert.Null(response.Error);

        _mockOperationService.Verify(x => x.PerformOperation(operationType, firstOperand, secondOperand), Times.Once);
    }

    [Fact]
    public void Get_ServiceThrowsArgumentException_ReturnsBadRequestWithError()
    {
        // Arrange
        var operationType = OperationType.ADD;
        var firstOperand = 5m;
        var secondOperand = 3m;
        var errorMessage = "Invalid operation type";

        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, firstOperand, secondOperand))
            .Throws(new ArgumentException(errorMessage));

        // Act
        var result = _controller.Get(operationType, firstOperand, secondOperand);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<OperationResponse>(badRequestResult.Value);
        
        Assert.False(response.Success);
        Assert.Null(response.Data);
        Assert.Equal(errorMessage, response.Error);
    }

    [Fact]
    public void Get_ServiceThrowsGenericException_ReturnsInternalServerError()
    {
        // Arrange
        var operationType = OperationType.ADD;
        var firstOperand = 5m;
        var secondOperand = 3m;

        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, firstOperand, secondOperand))
            .Throws(new Exception("Database connection failed"));

        // Act
        var result = _controller.Get(operationType, firstOperand, secondOperand);

        // Assert
        var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusCodeResult.StatusCode);
        
        var response = Assert.IsType<OperationResponse>(statusCodeResult.Value);
        Assert.False(response.Success);
        Assert.Null(response.Data);
        Assert.Equal("An unexpected error occurred while processing your request", response.Error);
    }

    [Theory]
    [InlineData(OperationType.ADD, 10, 5)]
    [InlineData(OperationType.SUBTRACT, 100, 25)]
    [InlineData(OperationType.MULTIPLY, 7, 8)]
    public void Get_DifferentOperationTypes_CallsServiceWithCorrectParameters(OperationType operationType, decimal first, decimal second)
    {
        // Arrange
        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, first, second))
            .Returns(42m);

        // Act
        _controller.Get(operationType, first, second);

        // Assert
        _mockOperationService.Verify(x => x.PerformOperation(operationType, first, second), Times.Once);
    }

    [Fact]
    public void Get_LogsInformation_WhenOperationIsPerformed()
    {
        // Arrange
        var operationType = OperationType.ADD;
        var firstOperand = 5m;
        var secondOperand = 3m;

        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, firstOperand, secondOperand))
            .Returns(8m);

        // Act
        _controller.Get(operationType, firstOperand, secondOperand);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Performing operation")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void Get_LogsError_WhenArgumentExceptionOccurs()
    {
        // Arrange
        var operationType = OperationType.ADD;
        var firstOperand = 5m;
        var secondOperand = 3m;
        var exception = new ArgumentException("Invalid operation");

        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, firstOperand, secondOperand))
            .Throws(exception);

        // Act
        _controller.Get(operationType, firstOperand, secondOperand);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Invalid operation type provided")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public void Get_LogsError_WhenUnexpectedExceptionOccurs()
    {
        // Arrange
        var operationType = OperationType.ADD;
        var firstOperand = 5m;
        var secondOperand = 3m;
        var exception = new Exception("Unexpected error");

        _mockOperationService
            .Setup(x => x.PerformOperation(operationType, firstOperand, secondOperand))
            .Throws(exception);

        // Act
        _controller.Get(operationType, firstOperand, secondOperand);

        // Assert
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("An unexpected error occurred")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
