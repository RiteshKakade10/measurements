namespace UnitConversionApi.Data
{
    public static class UnitDefinitions
    {
        // Base unit: Meter
        public static readonly Dictionary<string, double> LengthUnits =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "meter", 1 },
                { "kilometer", 1000 },
                { "centimeter", 0.01 },
                { "foot", 0.3048 },
                { "inch", 0.0254 },
                { "mile", 1609.34 }
            };

        // Base unit: Kilogram
        public static readonly Dictionary<string, double> WeightUnits =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "kilogram", 1 },
                { "gram", 0.001 },
                { "pound", 0.45359237 },
                { "ounce", 0.0283495 }
            };
    }
}