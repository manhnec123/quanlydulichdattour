using System.Text.Json.Serialization;

namespace Model
{
    /// <summary>Tên thuộc tính trùng tên cột để lớp DAL tự gán dữ liệu.</summary>
    public class UserModel
    {
        public string user_id { get; set; }
        public string email { get; set; }
        public string full_name { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public string role { get; set; }
        public bool is_locked { get; set; }
        public DateTime created_at { get; set; }

        /// <summary>Chỉ dùng trong BLL, không bao giờ trả ra ngoài API.</summary>
        [JsonIgnore]
        public string password_hash { get; set; }
    }
}
