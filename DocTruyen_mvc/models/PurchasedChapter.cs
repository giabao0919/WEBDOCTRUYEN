namespace DocTruyen.Models
{
    public class PurchasedChapter
    {
        public int UserId { get; set; }
        public int ChapId { get; set; }
        public decimal GiaMua { get; set; }
        public DateTime MuaLuc { get; set; } = DateTime.Now;

        public User? User { get; set; }
        public Chap? Chap { get; set; }
    }
}
