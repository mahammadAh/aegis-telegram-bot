# Aegis Bot Test Suite

This directory contains comprehensive unit tests for the Aegis Telegram Bot project.

## 🧪 Test Coverage

### **Services Tests**
- ✅ **AdminServiceTests** - Admin functionality and statistics
- ✅ **PolicyServiceTests** - Policy generation and error handling
- ✅ **UserServiceTests** - User management and state updates
- ✅ **PassportServiceTests** - Passport document handling
- ✅ **VRCServiceTests** - Vehicle registration document handling
- ✅ **LoggingServiceTests** - Logging functionality and error handling



## 🚀 Running Tests

### **Run All Tests**
```bash
dotnet test
```

### **Run Specific Test Class**
```bash
dotnet test --filter "FullyQualifiedName~AdminServiceTests"
```

### **Run Tests with Coverage**
```bash
dotnet test --collect:"XPlat Code Coverage"
```

### **Run Tests with Verbose Output**
```bash
dotnet test --verbosity normal
```

## 📊 Test Categories

### **Admin Functions**
- Admin authentication (`IsAdminAsync`)
- Policy summary reports (`GetPolicySummaryAsync`)
- Failed policies logging (`GetFailedPoliciesLogAsync`)
- System status monitoring (`GetSystemStatusAsync`)

### **Core Business Logic**
- Policy generation with success/failure tracking
- User state management
- Document upload and replacement
- Error handling and logging



## 🛠️ Test Dependencies

- **xUnit** - Testing framework
- **Moq** - Mocking framework
- **FluentAssertions** - Assertion library
- **Microsoft.Extensions.Logging** - Logging abstractions

## 📝 Test Patterns

### **Arrange-Act-Assert (AAA)**
All tests follow the AAA pattern:
```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedResult()
{
    // Arrange
    var mock = new Mock<IService>();
    mock.Setup(x => x.Method()).ReturnsAsync(expectedValue);
    
    // Act
    var result = await service.Method();
    
    // Assert
    result.Should().Be(expectedValue);
    mock.Verify(x => x.Method(), Times.Once);
}
```

### **Mocking Strategy**
- **Repository Layer** - Mocked for database operations
- **External Services** - Mocked for API calls
- **Logging** - Mocked for verification
- **MediatR** - Mocked for command/query handling

## 🔧 Test Configuration

Tests are configured in `AegisBot.Tests.csproj`:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>
  
  <ItemGroup>
    <PackageReference Include="xunit" Version="2.4.2" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.4.5" />
    <PackageReference Include="coverlet.collector" Version="3.2.0" />
    <PackageReference Include="Moq" Version="4.18.4" />
    <PackageReference Include="FluentAssertions" Version="6.8.0" />
  </ItemGroup>
</Project>
```

## 📈 Test Metrics

- **Total Tests**: 20+ test methods
- **Coverage Areas**: Services, Error Handling, Business Logic
- **Test Categories**: Unit Tests, Integration Tests
- **Mock Usage**: Repository, External Services, Logging

## 🎯 Test Goals

1. **Ensure Reliability** - All core functionality is tested
2. **Prevent Regressions** - Changes don't break existing features
3. **Document Behavior** - Tests serve as living documentation
4. **Enable Refactoring** - Safe to modify code with test coverage
5. **Improve Design** - Testable code is well-designed code 