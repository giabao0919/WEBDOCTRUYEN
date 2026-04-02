namespace DocTruyen.Models
{
    public class Truyen
    {
        public int Id { get; set; }

        public string? Ten { get; set; }

        public int? TacGiaId { get; set; }

        public string? Anh { get; set; }

        public string? MoTa { get; set; }

        public int LuotXem { get; set; }

        public byte TrangThai { get; set; }

        public int? NhomDichId { get; set; }

        public TacGia? TacGia { get; set; }
        public NhomDich? NhomDich { get; set; }

        public List<Chap> Chaps { get; set; } = new();
        public List<TruyenLoai> TruyenLoais { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
        public List<Rating> Ratings { get; set; } = new();
    }
}