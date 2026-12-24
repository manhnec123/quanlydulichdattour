namespace Model
{
    /// <summary>Kết quả tìm kiếm có phân trang.</summary>
    public class ResponseModel
    {
        public long TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public dynamic Data { get; set; }
    }
}
