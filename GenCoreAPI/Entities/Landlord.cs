namespace GenCoreAPI.Entities
{
    public class Landlord
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string CompanyName { get; set; } = string.Empty;
        public string TaxNumber { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;

        // Later: can have a method/property to get owned properties
    }
}
