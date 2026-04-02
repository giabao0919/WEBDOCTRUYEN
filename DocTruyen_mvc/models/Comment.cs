namespace DocTruyen.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TruyenId { get; set; }
        public int? ChapId { get; set; }
        public string NoiDung { get; set; } = string.Empty;
        public DateTime TaoLuc { get; set; } = DateTime.Now;
        public int? BinhLuanChaId { get; set; }

        public User? User { get; set; }
        public Truyen? Truyen { get; set; }
        public Chap? Chap { get; set; }
        public Comment? ParentComment { get; set; }
        public List<Comment> Replies { get; set; } = new();
    }
}
