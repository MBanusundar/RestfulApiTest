# Restful API Tests

This project contains automated tests for the [restful-api.dev](https://restful-api.dev/) API using C# and XUnit.

## Test Coverage

The test suite includes 7 tests covering the following scenarios:

1. **Test1_GetAllObjects_ReturnsSuccessAndList** - Retrieves all objects and validates the response
2. **Test2_CreateObject_ReturnsCreatedObject** - Creates a new object via POST and validates all fields
3. **Test3_GetSingleObject_ReturnsObject** - Gets a single object by ID
4. **Test4_UpdateObject_ReturnsUpdatedObject** - Updates an existing object via PUT
5. **Test5_DeleteObject_ReturnsSuccess** - Deletes an object and verifies it's removed
6. **Test6_GetNonExistentObject_ReturnsNotFound** - Tests error handling for non-existent objects
7. **Test7_CreateObjectWithoutData_ReturnsCreatedObject** - Creates an object with minimal data

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or later
- Internet connection (tests call live API)

## How to Run the Tests

### Option 1: Command Line

1. Clone the repository:
```bash
git clone <repository-url>
cd RestfulApiTests/RestfulApiTests
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Run all tests:
```bash
dotnet test
```

4. Run tests with detailed output:
```bash
dotnet test --logger "console;verbosity=detailed"
```

### Option 2: Visual Studio

1. Open `RestfulApiTests.sln` in Visual Studio
2. Build the solution (Ctrl+Shift+B)
3. Open Test Explorer (Test > Test Explorer)
4. Click "Run All" to execute all tests

### Option 3: Visual Studio Code

1. Open the project folder in VS Code
2. Install the C# extension
3. Open the terminal (Ctrl+`)
4. Run: `dotnet test`

## Project Structure

```
RestfulApiTests/
├── Models/
│   └── ApiObject.cs          # Data models for API objects
├── RestfulApiTests.cs        # Main test file with all test cases
├── RestfulApiTests.csproj    # Project configuration
└── README.md                 # This file
```

## Test Results

All tests make actual HTTP calls to the live API at `https://api.restful-api.dev/objects`. Each test is independent and creates/cleans up its own test data.

## Dependencies

- XUnit 2.9.2 - Testing framework
- Microsoft.NET.Test.Sdk 17.12.0 - Test SDK
- Newtonsoft.Json 13.0.3 - JSON serialization
- .NET 9.0 - Runtime framework
