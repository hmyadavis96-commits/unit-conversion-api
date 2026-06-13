using UnitConversionApi.Constants;
using UnitConversionApi.Models;
using UnitConversionApi.Services.Interfaces;

namespace UnitConversionApi.Services;

public class ConversionService : IConversionService
{
    public ConversionResponse Convert(ConversionRequest request)
    {
        double result;

        switch (request.Category.ToLower())
        {
            case "length":
                result = ConvertLength(request);
                break;

            case "weight":
                result = ConvertWeight(request);
                break;

            case "temperature":
                result = ConvertTemperature(request);
                break;

            default:
                throw new ArgumentException("Invalid category.");
        }

        return new ConversionResponse
        {
            Category = request.Category,
            FromUnit = request.FromUnit,
            ToUnit = request.ToUnit,
            OriginalValue = request.Value,
            ConvertedValue = result
        };
    }

    private double ConvertLength(ConversionRequest request)
    {
        if (request.FromUnit == "meter" &&
            request.ToUnit == "feet")
            return request.Value * ConversionConstants.MeterToFeet;

        if (request.FromUnit == "feet" &&
            request.ToUnit == "meter")
            return request.Value / ConversionConstants.MeterToFeet;

        throw new ArgumentException("Unsupported length conversion.");
    }

    private double ConvertWeight(ConversionRequest request)
    {
        if (request.FromUnit == "kg" &&
            request.ToUnit == "pound")
            return request.Value * ConversionConstants.KgToPound;

        if (request.FromUnit == "pound" &&
            request.ToUnit == "kg")
            return request.Value / ConversionConstants.KgToPound;

        throw new ArgumentException("Unsupported weight conversion.");
    }

    private double ConvertTemperature(ConversionRequest request)
    {
        if (request.FromUnit == "celsius" &&
            request.ToUnit == "fahrenheit")
            return (request.Value * 9 / 5) + 32;

        if (request.FromUnit == "fahrenheit" &&
            request.ToUnit == "celsius")
            return (request.Value - 32) * 5 / 9;

        throw new ArgumentException("Unsupported temperature conversion.");
    }
}