# Unit Conversion API

## Overview

This project is an ASP.NET Core Web API that converts numerical values between different units of measurement.

### Supported Categories

* **Length**

  * Meter
  * Kilometer
  * Centimeter
  * Foot
  * Inch
  * Mile

* **Weight / Mass**

  * Kilogram
  * Gram
  * Pound
  * Ounce

* **Temperature**

  * Celsius
  * Fahrenheit
  * Kelvin

---

## Project Structure

```
UnitConversionApi/
│
├── Controllers/
│   └── ConversionController.cs
│
├── Models/
│   ├── ConversionRequest.cs
│   └── ConversionResponse.cs
│
├── Services/
│   ├── IConversionService.cs
│   └── ConversionService.cs
│
├── Data/
│   └── UnitDefinitions.cs
│
├── Program.cs
└── README.md
```

---

## Technologies Used

* ASP.NET Core Web API
* C#
* .NET
* Dependency Injection

---

## Running the Project Locally

### Prerequisites

* .NET SDK installed (latest stable version supported by the project)

### Clone the repository

```bash
git clone <repository-url>
cd <repository-folder>
```

### Restore dependencies

```bash
dotnet restore
```

### Build the project

```bash
dotnet build
```

### Run the application

```bash
dotnet run
```

The application will start and display the local URL in the terminal, for example:

```
http://localhost:5070
```

---

## API Endpoint

### Convert Units

**POST**

```
/api/conversion/convert
```

### Sample Request

```json
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "value": 10
}
```

### Sample Response

```json
{
  "originalValue": 10,
  "fromUnit": "meter",
  "toUnit": "foot",
  "convertedValue": 32.8084
}
```

---

## Example Requests

### Length Conversion

```json
{
  "category": "length",
  "fromUnit": "kilometer",
  "toUnit": "meter",
  "value": 2
}
```

### Weight Conversion

```json
{
  "category": "weight",
  "fromUnit": "kilogram",
  "toUnit": "pound",
  "value": 5
}
```

### Temperature Conversion

```json
{
  "category": "temperature",
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "value": 100
}
```

