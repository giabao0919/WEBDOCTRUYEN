namespace DocTruyen.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal SoTien { get; set; }
        public string? LoaiGD { get; set; } // 'RECHARGE', 'PURCHASE'
        public byte? TrangThai { get; set; } // 0: Chờ, 1: Thành công, 2: Thất bại
        public DateTime TaoLuc { get; set; } = DateTime.Now;

        public User? User { get; set; }
    }
}
