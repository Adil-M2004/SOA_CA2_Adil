using System.Reflection;
using SOA_CA2_Adil.Dtos;
using SOA_CA2_Adil.Models;


namespace SOA_CA2_Adil.Data
{
    public interface ICarRepository
    {
        Task<List<MakeDto>> ListMakesAsync();
    Task<MakeDto?> GetMakeAsync(int id);
    Task<int> AddMakeAsync(Make item);
    Task<bool> UpdateMakeAsync(Make item);
    Task<bool> DeleteMakeAsync(int id);
    Task<List<CarModelDto>> ListCarModelsAsync();
    Task<CarModelDto?> GetCarModelAsync(int id);
    Task<int> AddCarModelAsync(CarModel item);
    Task<bool> UpdateCarModelAsync(CarModel item);
    Task<bool> DeleteCarModelAsync(int id);
    Task<List<ListingDto>> ListListingsAsync(int? makeId, int? maxPriceEuro);
    Task<ListingDto?> GetListingAsync(int id);
    Task<int> AddListingAsync(Listing item);
    Task<bool> UpdateListingAsync(Listing item);
    Task<bool> DeleteListingAsync(int id);
}