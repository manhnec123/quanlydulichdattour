namespace Model
{
    public static class Role
    {
        public const string Customer = "Customer";
        public const string Staff = "Staff";
        public const string Admin = "Admin";
        /// <summary>Dùng cho [Authorize(Roles = Role.StaffOrAdmin)].</summary>
        public const string StaffOrAdmin = "Staff,Admin";
    }
}
