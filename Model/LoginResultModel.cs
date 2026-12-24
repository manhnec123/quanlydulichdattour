namespace Model
{
    public class LoginResultModel
    {
        public string token { get; set; }
        public DateTime expires_at { get; set; }
        public UserModel user { get; set; }
    }
}
