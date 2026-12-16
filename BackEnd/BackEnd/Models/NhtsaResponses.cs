using System.Text.Json.Serialization;

namespace BackEnd.Models
{
    internal sealed class NhtsaApiResponse<T>
    {
        [JsonPropertyName("Count")]
        public int Count { get; set; }

        [JsonPropertyName("Message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("Results")]
        public List<T> Results { get; set; } = [];
    }

    internal sealed class NhtsaMakeItem
    {
        [JsonPropertyName("Make_ID")]
        public int MakeId { get; set; }

        [JsonPropertyName("Make_Name")]
        public string MakeName { get; set; } = string.Empty;
    }

    internal sealed class NhtsaVehicleTypeItem
    {
        [JsonPropertyName("VehicleTypeId")]
        public int VehicleTypeId { get; set; }

        [JsonPropertyName("VehicleTypeName")]
        public string VehicleTypeName { get; set; } = string.Empty;
    }

    internal sealed class NhtsaModelItem
    {
        [JsonPropertyName("Make_ID")]
        public int MakeId { get; set; }

        [JsonPropertyName("Make_Name")]
        public string MakeName { get; set; } = string.Empty;

        [JsonPropertyName("Model_ID")]
        public int ModelId { get; set; }

        [JsonPropertyName("Model_Name")]
        public string ModelName { get; set; } = string.Empty;

        [JsonPropertyName("VehicleTypeId")]
        public int? VehicleTypeId { get; set; }

        [JsonPropertyName("VehicleTypeName")]
        public string? VehicleTypeName { get; set; }
    }
}
