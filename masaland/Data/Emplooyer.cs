namespace MasaLand.Data
{
    public class Emplooyer
    {
        public int EmplooyerId { get; set; }

        public string FullName { get; set; } = null!;
        public string ComponyName { get; set; } = null!;
        public string Adress { get; set; } = null!;
        public string? TaxAdress { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Birtday { get; set; }
    }
}
