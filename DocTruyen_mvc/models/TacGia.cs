namespace DocTruyen.Models
{
    public class TacGia
    {
        public int Id { get; set; }
        public string? Ten { get; set; }
        public string? TieuSu { get; set; }
        public string? AnhDaiDien { get; set; }

        public List<Truyen> Truyens { get; set; } = new();
    }
}