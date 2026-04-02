namespace DocTruyen.Models
{
    public class NhomDich
    {
        public int Id { get; set; }
        public string TenNhom { get; set; } = string.Empty;
        public string? Mota { get; set; }
        public int? TruongNhomId { get; set; }

        public List<Truyen> Truyens { get; set; } = new();
    }
}
