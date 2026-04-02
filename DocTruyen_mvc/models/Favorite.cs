namespace DocTruyen.Models
{
    public class Favorite
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TruyenId { get; set; }
        public DateTime ThemLuc { get; set; }

        public User? User { get; set; }
        public Truyen? Truyen { get; set; }
    }
}