# Unit Conversion API

## Overview

Unit Conversion API is an ASP.NET Core Web API that allows users to convert numerical values between different units of measurement.

Supported conversion categories:

* Length
* Weight/Mass
* Temperature

The application is designed using Dependency Injection and a Service Layer architecture to promote maintainability, scalability, and testability.

---

## Technologies Used

* ASP.NET Core Web API (.NET 9)
* C#
* Swagger / OpenAPI
* Dependency Injection
* Visual Studio 2022

---

## Project Structure

```text
UnitConversionApi
│
├── Controllers
│   └── ConversionController.cs
│
├── Services
│   ├── Interfaces
│   │   └── IConversionService.cs
│   └── ConversionService.cs
│
├── Models
│   ├── ConversionRequest.cs
│   └── ConversionResponse.cs
│
├── Program.cs
├── appsettings.json
└── README.md
```

---

## Prerequisites

Before running the project, ensure the following software is installed:

* .NET 9 SDK
* Visual Studio 2022 or later

---

## How to Run the Project

### Clone the Repository

```bash
git clone <repository-url>
```

### Navigate to Project Folder

```bash
cd UnitConversionApi
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Application

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

### Open Swagger

After the application starts, open:

```text
https://localhost:<port>/swagger
```

or

```text
http://localhost:<port>/swagger
```

The exact port number will be displayed in the console output.

---

## API Endpoint

### Convert Units

**POST**

```text
/api/conversion
```

### Request Body

```json
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "feet",
  "value": 10
}
```

### Response

```json
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "feet",
  "originalValue": 10,
  "convertedValue": 32.8084
}
```
### some More examples

### Request Body 1
```json
{
  "category": "weight",
  "fromUnit": "kg",
  "toUnit": "pound",
  "value": 50
}
```
### Response 1
```json
{
  "category": "weight",
  "fromUnit": "pound",
  "toUnit": "kg",
  "originalValue": 100,
  "convertedValue": 45.35929094356398
}
```

### Request Body 2
```json
{
  "category": "temperature",
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "value": 25
}
```
### Response 2
```json
{
  "category": "temperature",
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "originalValue": 25,
  "convertedValue": 77
}
```
---

## Supported Conversions

### Length

* Meter → Feet
* Feet → Meter

### Weight

* Kilogram → Pound
* Pound → Kilogram

### Temperature

* Celsius → Fahrenheit
* Fahrenheit → Celsius

---

## Design Decisions

### Dependency Injection

The application uses ASP.NET Core's built-in Dependency Injection container. The conversion logic is abstracted behind the `IConversionService` interface and injected into the controller using constructor injection.

### Service Layer

Business logic is separated from the controller and implemented in a dedicated service class to maintain separation of concerns.

### Extensibility

The solution is structured to support additional conversion categories and units in the future with minimal changes.

---

## Future Improvements

* Add support for more conversion categories
* Add unit tests using xUnit
* Add request validation
* Add global exception handling middleware
* Store conversion configurations in a database

---

## Author

Harsh Yadav
