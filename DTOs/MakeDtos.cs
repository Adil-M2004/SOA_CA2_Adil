using System.ComponentModel.DataAnnotations;

namespace SOA_CA2_Adil.Dtos;

public record MakeCreateDto(
    [Required, StringLength(100)] string Name);

public record MakeUpdateDto(
    [Required, StringLength(100)] string Name);

public record MakeDto(int Id, string Name);
