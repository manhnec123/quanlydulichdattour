using Model;

namespace DAL
{
    public interface IUserRepository
    {
        bool Create(UserModel model);
        UserModel GetByEmail(string email);
        UserModel GetDatabyID(string id);
        bool UpdateProfile(string id, UpdateProfileModel model);
        bool ChangePassword(string id, string passwordHash);
        bool SetRole(string id, string role);
        bool SetLock(string id, bool isLocked);
        List<UserModel> Search(int pageIndex, int pageSize, out long total, string keyword, string role);
    }
}
