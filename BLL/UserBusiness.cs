using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DAL;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model;

namespace BLL
{
    public class UserBusiness : IUserBusiness
    {
        private const int TokenMinutes = 60;
        private const int BcryptWorkFactor = 11;

        // Dùng khi email không tồn tại, để thời gian trả lời không lộ email nào đã đăng ký.
        private static readonly string DummyHash = BCrypt.Net.BCrypt.HashPassword("khong-ai-dung", BcryptWorkFactor);

        private readonly IUserRepository _res;
        private readonly string _secret;

        public UserBusiness(IUserRepository res, IConfiguration configuration)
        {
            _res = res;
            _secret = configuration["AppSettings:Secret"];
        }

        public LoginResultModel Authenticate(string email, string password)
        {
            var user = _res.GetByEmail(NormalizeEmail(email));
            var matched = BCrypt.Net.BCrypt.Verify(password, user?.password_hash ?? DummyHash);
            if (user == null || !matched) return null;

            if (user.is_locked)
                throw new BusinessException("Tài khoản đang bị khóa. Vui lòng liên hệ công ty để được hỗ trợ.");
            return CreateLogin(user);
        }

        /// <summary>Khách tự đăng ký, luôn là vai trò Customer.</summary>
        public LoginResultModel Register(RegisterModel model)
        {
            return CreateLogin(CreateUser(model, Role.Customer));
        }

        public UserModel Create(CreateUserModel model)
        {
            return CreateUser(model, model.role);
        }

        public UserModel GetDatabyID(string id)
        {
            return _res.GetDatabyID(id);
        }

        public UserModel UpdateProfile(string id, UpdateProfileModel model)
        {
            model.full_name = model.full_name.Trim();
            _res.UpdateProfile(id, model);
            return _res.GetDatabyID(id);
        }

        public bool ChangePassword(string id, ChangePasswordModel model)
        {
            var user = _res.GetDatabyID(id);
            if (!BCrypt.Net.BCrypt.Verify(model.current_password, user.password_hash))
                throw new BusinessException("Mật khẩu hiện tại không đúng.");
            return _res.ChangePassword(id, HashPassword(model.new_password));
        }

        // Admin không tự đổi được mình, nhờ vậy hệ thống luôn còn ít nhất một Admin.
        public UserModel SetRole(string currentUserId, SetRoleModel model)
        {
            if (model.user_id == currentUserId)
                throw new BusinessException("Bạn không thể đổi vai trò của chính mình.");
            _res.SetRole(model.user_id, model.role);
            return _res.GetDatabyID(model.user_id);
        }

        public UserModel SetLock(string currentUserId, SetLockModel model)
        {
            if (model.user_id == currentUserId)
                throw new BusinessException("Bạn không thể khóa tài khoản của chính mình.");
            _res.SetLock(model.user_id, model.is_locked.Value);
            return _res.GetDatabyID(model.user_id);
        }

        public List<UserModel> Search(int pageIndex, int pageSize, out long total, string keyword, string role)
        {
            return _res.Search(pageIndex, pageSize, out total, (keyword ?? "").Trim(), role ?? "");
        }

        private UserModel CreateUser(RegisterModel model, string role)
        {
            var user = new UserModel
            {
                user_id = Guid.NewGuid().ToString(),
                email = NormalizeEmail(model.email),
                full_name = model.full_name.Trim(),
                phone = model.phone,
                role = role,
                password_hash = HashPassword(model.password)
            };
            _res.Create(user);
            return _res.GetDatabyID(user.user_id);
        }

        private LoginResultModel CreateLogin(UserModel user)
        {
            var expires = DateTime.UtcNow.AddMinutes(TokenMinutes);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
            var token = new JwtSecurityToken(
                claims: new[]
                {
                    new Claim("sub", user.user_id),
                    new Claim("name", user.full_name),
                    new Claim("role", user.role)
                },
                expires: expires,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new LoginResultModel
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expires_at = expires,
                user = user
            };
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private static string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password, BcryptWorkFactor);
    }
}
