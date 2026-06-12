using UnitConversionApi.Data;

namespace UnitConversionApi.Services
{
    public class ConversionService : IConversionService
    {
        public double Convert(
            string category,
            string fromUnit,
            string toUnit,
            double value)
        {
            category = category.ToLower();

            switch (category)
            {
                case "length":
                    return ConvertUsingFactor(
                        UnitDefinitions.LengthUnits,
                        fromUnit,
                        toUnit,
                        value);

                case "weight":
                case "mass":
                    return ConvertUsingFactor(
                        UnitDefinitions.WeightUnits,
                        fromUnit,
                        toUnit,
                        value);

                case "temperature":
                    return ConvertTemperature(
                        fromUnit.ToLower(),
                        toUnit.ToLower(),
                        value);

                default:
                    throw new Exception("Unsupported category.");
            }
        }

        private double ConvertUsingFactor(
            Dictionary<string, double> units,
            string from,
            string to,
            double value)
        {
            if (!units.ContainsKey(from))
                throw new Exception($"Unsupported unit: {from}");

            if (!units.ContainsKey(to))
                throw new Exception($"Unsupported unit: {to}");

            double baseValue = value * units[from];
            return baseValue / units[to];
        }

        private double ConvertTemperature(
            string from,
            string to,
            double value)
        {
            if (from == to)
                return value;

            // Celsius
            if (from == "celsius" && to == "fahrenheit")
                return (value * 9 / 5) + 32;

            if (from == "fahrenheit" && to == "celsius")
                return (value - 32) * 5 / 9;

            if (from == "celsius" && to == "kelvin")
                return value + 273.15;

            if (from == "kelvin" && to == "celsius")
                return value - 273.15;

            // Fahrenheit <-> Kelvin
            if (from == "fahrenheit" && to == "kelvin")
                return ((value - 32) * 5 / 9) + 273.15;

            if (from == "kelvin" && to == "fahrenheit")
                return ((value - 273.15) * 9 / 5) + 32;

            throw new Exception("Unsupported temperature conversion.");
        }
    }
}