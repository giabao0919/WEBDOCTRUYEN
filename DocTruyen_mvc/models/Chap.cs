namespace DocTruyen.Models
{
    public class Chap
    {
        public int Id { get; set; }

        public int TruyenId { get; set; }

        public double SoChap { get; set; }

        public string? TieuDe { get; set; }

        public string? NoiDung { get; set; }

        public DateTime NgayDang { get; set; }

        public int GiaTien { get; set; } = 0; // Giá coin mở khóa. 0 = Miễn phí.

        public Truyen? Truyen { get; set; }
    }
}