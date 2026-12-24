using System.ComponentModel.DataAnnotations;

namespace Model
{
    // Dữ liệu gửi lên các API tài khoản. Sai quy tắc thì API tự trả 400 kèm lỗi từng ô.

    public static class Rules
    {
        public const string Phone = @"^0\d{9}$";
        public const string PhoneError = "Số điện thoại gồm 10 chữ số, bắt đầu bằng 0.";
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string EmailError = "Email không đúng định dạng.";
        public const string EmailRequired = "Vui lòng nhập email.";
        public const string NameRequired = "Vui lòng nhập họ tên.";
        public const string NameError = "Họ tên tối đa 100 ký tự.";
        public const string PasswordRequired = "Vui lòng nhập mật khẩu.";
        public const string PasswordError = "Mật khẩu từ 8 đến 64 ký tự.";
    }

    public class AuthenticateModel
    {
        [Required(ErrorMessage = Rules.EmailRequired)]
        public string email { get; set; }

        [Required(ErrorMessage = Rules.PasswordRequired)]
        public string password { get; set; }
    }

    public class RegisterModel
    {
        [Required(ErrorMessage = Rules.NameRequired), StringLength(100, ErrorMessage = Rules.NameError)]
        public string full_name { get; set; }

        [Required(ErrorMessage = Rules.EmailRequired), StringLength(150, ErrorMessage = Rules.EmailError)]
        [RegularExpression(Rules.Email, ErrorMessage = Rules.EmailError)]
        public string email { get; set; }

        [RegularExpression(Rules.Phone, ErrorMessage = Rules.PhoneError)]
        public string phone { get; set; }

        [Required(ErrorMessage = Rules.PasswordRequired)]
        [StringLength(64, MinimumLength = 8, ErrorMessage = Rules.PasswordError)]
        public string password { get; set; }
    }

    /// <summary>Admin tạo tài khoản nhân viên hoặc Admin khác.</summary>
    public class CreateUserModel : RegisterModel
    {
        [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
        [RegularExpression("^(Staff|Admin)$", ErrorMessage = "Chỉ tạo được tài khoản Nhân viên hoặc Admin.")]
        public string role { get; set; }
    }

    public class UpdateProfileModel
    {
        [Required(ErrorMessage = Rules.NameRequired), StringLength(100, ErrorMessage = Rules.NameError)]
        public string full_name { get; set; }

        [RegularExpression(Rules.Phone, ErrorMessage = Rules.PhoneError)]
        public string phone { get; set; }

        [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
        public string address { get; set; }
    }

    public class ChangePasswordModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
        public string current_password { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = Rules.PasswordError)]
        public string new_password { get; set; }
    }

    public class SetRoleModel
    {
        [Required(ErrorMessage = "Thiếu mã tài khoản.")]
        public string user_id { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn vai trò.")]
        [RegularExpression("^(Customer|Staff|Admin)$", ErrorMessage = "Vai trò không hợp lệ.")]
        public string role { get; set; }
    }

    public class SetLockModel
    {
        [Required(ErrorMessage = "Thiếu mã tài khoản.")]
        public string user_id { get; set; }

        [Required(ErrorMessage = "Thiếu trạng thái khóa.")]
        public bool? is_locked { get; set; }
    }

    public class UserSearchModel
    {
        [Range(1, 100000, ErrorMessage = "Số trang không hợp lệ.")]
        public int page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Mỗi trang từ 1 đến 100 dòng.")]
        public int pageSize { get; set; } = 20;

        public string keyword { get; set; }
        public string role { get; set; }
    }
}
