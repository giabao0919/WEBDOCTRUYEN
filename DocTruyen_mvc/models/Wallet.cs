namespace DocTruyen.Models
{
    public class Wallet
    {
        public int UserId { get; set; }
        public decimal SoDu { get; set; } = 0;
        public DateTime CapNhatLuc { get; set; } = DateTime.Now;

        public User? User { get; set; }
    }
}
