namespace DocTruyen.Models
{
    public class Rating
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TruyenId { get; set; }
        public int SaoSo { get; set; } // 1-5
        public string? NhanXet { get; set; }
        public DateTime TaoLuc { get; set; } = DateTime.Now;

        public User? User { get; set; }
        public Truyen? Truyen { get; set; }
    }
}
