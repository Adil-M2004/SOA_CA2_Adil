namespace SOA_CA2_Adil.Models
{

    public class Make
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<CarModel> Models { get; set; } = [];
    }

    public class CarModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int MakeId { get; set; }
        public Make Make { get; set; } = null!;
        public List<Listing> Listings { get; set; } = [];
    }

    public class Listing
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public int PriceEuro { get; set; }
        public int MileageKm { get; set; }
        public int CarModelId { get; set; }
        public CarModel CarModel { get; set; } = null!;
    }

}
