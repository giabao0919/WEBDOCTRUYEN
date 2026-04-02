namespace DocTruyen.Models
{
    public class User
    {
        public int Id { get; set; }

        public string? TaiKhoan { get; set; }

        public string? MatKhau { get; set; }

        public int CapDo { get; set; } = 1; // 1 = Thành viên, 2 = Admin
    }
}