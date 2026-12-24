namespace Model
{
    /// <summary>Lỗi nghiệp vụ, nội dung hiện được cho người dùng. API trả về mã 400.</summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
