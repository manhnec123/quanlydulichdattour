using DAL.Helper;
using Model;

namespace DAL
{
    public class UserRepository : RepositoryBase, IUserRepository
    {
        public UserRepository(IDatabaseHelper dbHelper) : base(dbHelper) { }

        public bool Create(UserModel model)
        {
            return Execute("sp_user_create",
                "@user_id", model.user_id,
                "@email", model.email,
                "@password_hash", model.password_hash,
                "@full_name", model.full_name,
                "@phone", model.phone,
                "@role", model.role);
        }

        public UserModel GetByEmail(string email)
        {
            return Query("sp_user_get_by_email", "@email", email).ConvertTo<UserModel>().FirstOrDefault();
        }

        public UserModel GetDatabyID(string id)
        {
            return Query("sp_user_get_by_id", "@user_id", id).ConvertTo<UserModel>().FirstOrDefault();
        }

        public bool UpdateProfile(string id, UpdateProfileModel model)
        {
            return Execute("sp_user_update_profile",
                "@user_id", id,
                "@full_name", model.full_name,
                "@phone", model.phone,
                "@address", model.address);
        }

        public bool ChangePassword(string id, string passwordHash)
        {
            return Execute("sp_user_change_password", "@user_id", id, "@password_hash", passwordHash);
        }

        public bool SetRole(string id, string role)
        {
            return Execute("sp_user_set_role", "@user_id", id, "@role", role);
        }

        public bool SetLock(string id, bool isLocked)
        {
            return Execute("sp_user_set_lock", "@user_id", id, "@is_locked", isLocked);
        }

        public List<UserModel> Search(int pageIndex, int pageSize, out long total, string keyword, string role)
        {
            var table = Query("sp_user_search",
                "@page_index", pageIndex,
                "@page_size", pageSize,
                "@keyword", keyword,
                "@role", role);
            total = GetTotal(table);
            return table.ConvertTo<UserModel>();
        }
    }
}
