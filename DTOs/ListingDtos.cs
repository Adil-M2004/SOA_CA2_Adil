using System.ComponentModel.DataAnnotations;

namespace SOA_CA2_Adil.Dtos;

public record ListingCreateDto(
    [Required, StringLength(160)] string Title,
    [Range(1886, 2100)] int Year,
    [Range(0, 10000000)] int PriceEuro,
    [Range(0, 5000000)] int MileageKm,
    [Range(1, int.MaxValue)] int CarModelId);

public record ListingUpdateDto(
    [Required, StringLength(160)] string Title,
    [Range(1886, 2100)] int Year,
    [Range(0, 10000000)] int PriceEuro,
    [Range(0, 5000000)] int MileageKm,
    [Range(1, int.MaxValue)] int CarModelId);

public record ListingDto(int Id, string Title, int Year, int PriceEuro, int MileageKm, int CarModelId, string ModelName, string MakeName);
