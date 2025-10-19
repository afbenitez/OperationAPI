# WebApplication

A simple .NET 8 Web API for mathematical operations (ADD, SUBTRACT, MULTIPLY).

## Quick Start

### Prerequisites
- .NET 8 SDK

### Build & Run
```bash
# Clone and navigate to project
cd WebApplication

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run in development mode
dotnet run
```

### Development URLs
- **API**: https://localhost:7227
- **Swagger UI**: https://localhost:7227/swagger

### Testing
```bash
# Run all tests
dotnet test

# Run tests with coverage
dotnet test WebApplication.Tests
```

### API Usage
```
GET /Operation?operationType=ADD&firstOperand=5&secondOperand=3
```

**Operation Types**: `ADD`, `SUBTRACT`, `MULTIPLY`