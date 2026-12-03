namespace SOA_CA2_Adil.Data
{
    public class CarRepository : ICarRepository
    {
        private readonly CarContext context;

        public CarRepository(CarContext context)
        {
            this.context = context;
        }

        // Keep your existing repository methods inside this class.
    }