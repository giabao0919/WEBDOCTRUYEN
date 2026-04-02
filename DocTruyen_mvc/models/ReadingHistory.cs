namespace DocTruyen.Models
{
    public class ReadingHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TruyenId { get; set; }
        public int ChapId { get; set; }
        public DateTime DocLanCuoi { get; set; }

        public User? User { get; set; }
        public Truyen? Truyen { get; set; }
        public Chap? Chap { get; set; }
    }
}