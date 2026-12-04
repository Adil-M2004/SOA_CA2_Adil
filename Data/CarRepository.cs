
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SOA_CA2_Adil.Data;
using SOA_CA2_Adil.Dtos;
using SOA_CA2_Adil.Models;

namespace SOA_CA2_Adil.Data;

public class CarRepository(CarContext context) : ICarRepository
{
    public async Task<List<MakeDto>> ListMakesAsync()
    {
        IQueryable<Make> query = context.Makes;
        return await ProjectMakes(query.OrderBy(make => make.Id)).ToListAsync();
    }

    public Task<MakeDto?> GetMakeAsync(int id) =>
        ProjectMakes(context.Makes.Where(make => make.Id == id)).SingleOrDefaultAsync();

    public async Task<int> AddMakeAsync(Make item)
    {
        context.Makes.Add(item);
        await context.SaveChangesAsync();
        return item.Id;
    }

    public async Task<bool> UpdateMakeAsync(Make item) =>
        await context.Makes.Where(make => make.Id == item.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(make => make.Name, item.Name)) == 1;

    public async Task<bool> DeleteMakeAsync(int id) =>
        await context.Makes.Where(make => make.Id == id).ExecuteDeleteAsync() == 1;

    private static IQueryable<MakeDto> ProjectMakes(IQueryable<Make> query) =>
        query.Select(make => new MakeDto(make.Id, make.Name));

    public async Task<List<CarModelDto>> ListCarModelsAsync()
    {
        IQueryable<CarModel> query = context.CarModels;
        return await ProjectCarModels(query.OrderBy(model => model.Id)).ToListAsync();
    }

    public Task<CarModelDto?> GetCarModelAsync(int id) =>
        ProjectCarModels(context.CarModels.Where(model => model.Id == id)).SingleOrDefaultAsync();

    public async Task<int> AddCarModelAsync(CarModel item)
    {
        context.CarModels.Add(item);
        await context.SaveChangesAsync();
        return item.Id;
    }

    public async Task<bool> UpdateCarModelAsync(CarModel item) =>
        await context.CarModels.Where(model => model.Id == item.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(model => model.Name, item.Name)
                .SetProperty(model => model.MakeId, item.MakeId)) == 1;

    public async Task<bool> DeleteCarModelAsync(int id) =>
        await context.CarModels.Where(model => model.Id == id).ExecuteDeleteAsync() == 1;

    private static IQueryable<CarModelDto> ProjectCarModels(IQueryable<CarModel> query) =>
        query.Select(model => new CarModelDto(model.Id, model.Name, model.MakeId, model.Make.Name));

    public async Task<List<ListingDto>> ListListingsAsync(int? makeId, int? maxPriceEuro)
    {
        IQueryable<Listing> query = context.Listings;
        if (makeId.HasValue)
            query = query.Where(listing => listing.CarModel.MakeId == makeId.Value);
        if (maxPriceEuro.HasValue)
            query = query.Where(listing => listing.PriceEuro <= maxPriceEuro.Value);

        return await ProjectListings(query.OrderBy(listing => listing.Id)).ToListAsync();
    }

    public Task<ListingDto?> GetListingAsync(int id) =>
        ProjectListings(context.Listings.Where(listing => listing.Id == id)).SingleOrDefaultAsync();

    public async Task<int> AddListingAsync(Listing item)
    {
        context.Listings.Add(item);
        await context.SaveChangesAsync();
        return item.Id;
    }

    public async Task<bool> UpdateListingAsync(Listing item) =>
        await context.Listings.Where(listing => listing.Id == item.Id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(listing => listing.Title, item.Title)
                .SetProperty(listing => listing.Year, item.Year)
                .SetProperty(listing => listing.PriceEuro, item.PriceEuro)
                .SetProperty(listing => listing.MileageKm, item.MileageKm)
                .SetProperty(listing => listing.CarModelId, item.CarModelId)) == 1;

    public async Task<bool> DeleteListingAsync(int id) =>
        await context.Listings.Where(listing => listing.Id == id).ExecuteDeleteAsync() == 1;

    private static IQueryable<ListingDto> ProjectListings(IQueryable<Listing> query) =>
        query.Select(listing => new ListingDto(listing.Id, listing.Title, listing.Year, listing.PriceEuro, listing.MileageKm, listing.CarModelId, listing.CarModel.Name, listing.CarModel.Make.Name));

    public static bool IsRelationshipConflict(Exception exception) =>
        exception is SqliteException { SqliteExtendedErrorCode: 787 or 1811 } ||
        exception is DbUpdateException
        {
            InnerException: SqliteException { SqliteExtendedErrorCode: 787 or 1811 }
        };
}
