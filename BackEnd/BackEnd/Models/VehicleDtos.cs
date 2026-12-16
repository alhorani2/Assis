namespace BackEnd.Models
{
    public sealed record AllMakes(int MakeId, string MakeName);
    public sealed record VehicleTypeDto(int VehicleTypeId, string VehicleTypeName);

    public sealed record VehicleModelDto(
    int MakeId,
    string MakeName,
    int ModelId,
    string ModelName,
    int? VehicleTypeId,
    string? VehicleTypeName);

}
