namespace DocTruyen.Models
{
    public class TruyenLoai
    {
        public int TruyenId { get; set; }

        public int LoaiId { get; set; }

        public Truyen? Truyen { get; set; }

        public Loai? Loai { get; set; }
    }
}