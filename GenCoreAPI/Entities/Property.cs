namespace GenCoreAPI.Entities
{
    public class Property
    {
        public int Id { get; set; }

        public int? LandlordId { get; set; }

        // description
        public string Description { get; set; } = string.Empty;
        public double Bedroom { get; set; }
        public double Bathroom { get; set; }
        public bool HasParking { get; set; }

        // Availability and Pricing
        public decimal RentAmount { get; set; }
        public decimal? DepositAmount { get; set; }
        public DateTime AvailableFrom { get; set; } = DateTime.UtcNow;
        public bool IsAvailable { get; set; } = true;

        // location
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;

        public double SizeInSquareMeters { get; set; }

        // Tracking
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public Property() { }



























        //public int Id { get; set; }

        //// Ownership (keep reference by ID only — no navigation property)
        //public int LandlordId { get; set; }

        //// Basic Info
        //public string Title { get; set; } = string.Empty;
        //public string Description { get; set; } = string.Empty;
        //public string Type { get; set; } = string.Empty; // e.g., "Apartment", "House", "Cottage", "Flat"

        //// Features
        //public double Bedroom { get; set; }
        //public double Bathroom { get; set; }
        //public bool HasParking { get; set; }
        //public bool HasGarden { get; set; }
        //public bool IsFurnished { get; set; }
        //public double SizeInSquareMeters { get; set; } // optional: useful for filtering/search

        //// Availability and Pricing
        //public decimal RentAmount { get; set; }
        //public decimal? DepositAmount { get; set; } // optional
        //public DateTime AvailableFrom { get; set; } = DateTime.UtcNow;
        //public bool IsAvailable { get; set; } = true;

        //// Location
        //public string Street { get; set; } = string.Empty;
        //public string City { get; set; } = string.Empty;
        //public string Province { get; set; } = string.Empty;
        //public string PostalCode { get; set; } = string.Empty;

        //// Media (images or attachments)
        //public string? MainImageUrl { get; set; } // optional, store main photo path
        //public string? GalleryFolderPath { get; set; } // optional, if multiple images stored in a folder

        //// Tracking
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //public DateTime? UpdatedAt { get; set; }
    }
}
