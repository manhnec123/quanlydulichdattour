using Model;

namespace BLL
{
    public interface IUserBusiness
    {
        /// <returns>null nếu sai email hoặc mật khẩu.</returns>
        LoginResultModel Authenticate(string email, string password);
        LoginResultModel Register(RegisterModel model);
        UserModel Create(CreateUserModel model);
        UserModel GetDatabyID(string id);
        UserModel UpdateProfile(string id, UpdateProfileModel model);
        bool ChangePassword(string id, ChangePasswordModel model);
        UserModel SetRole(string currentUserId, SetRoleModel model);
        UserModel SetLock(string currentUserId, SetLockModel model);
        List<UserModel> Search(int pageIndex, int pageSize, out long total, string keyword, string role);
    }
}
