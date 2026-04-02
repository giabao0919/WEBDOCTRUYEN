namespace DocTruyen.Models
{
    public class Loai
    {
        public int Id { get; set; }
        public string? Ten { get; set; }

        public List<TruyenLoai> TruyenLoais { get; set; } = new();
    }
}