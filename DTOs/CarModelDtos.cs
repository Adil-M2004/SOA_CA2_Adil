
    using System.ComponentModel.DataAnnotations;

   namespace SOA_CA2_Adil.DTOs;

    public record CarModelCreateDto(
        [Required, StringLength(100)] string Name,
        [Range(1, int.MaxValue)] int MakeId);

    public record CarModelUpdateDto(
        [Required, StringLength(100)] string Name,
        [Range(1, int.MaxValue)] int MakeId);

    public record CarModelDto(int Id, string Name, int MakeId, string MakeName);
