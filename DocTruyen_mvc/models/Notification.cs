namespace DocTruyen.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public bool DaDoc { get; set; } = false;
        public DateTime TaoLuc { get; set; } = DateTime.Now;
        public string? LienKet { get; set; }

        public User? User { get; set; }
    }
}
