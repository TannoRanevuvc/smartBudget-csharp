using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartBudget.Utils
{
    public static class JsonHelper
    {
        public static JsonSerializerOptions Options => new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
    }
}