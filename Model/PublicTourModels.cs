using System.ComponentModel.DataAnnotations;

namespace Model
{
    // Dữ liệu cho trang khách. Tách khỏi TourModel để không lộ thông tin nội bộ
    // như tổng số chỗ, trạng thái hay người tạo.

    /// <summary>Tour trong kết quả tìm kiếm của khách.</summary>
    public class PublicTourModel
    {
        public string tour_id { get; set; }
        public string tour_name { get; set; }
        public string location { get; set; }
        public int duration_days { get; set; }
        public string cover_url { get; set; }
        /// <summary>Giá người lớn thấp nhất trong các chuyến khớp điều kiện lọc.</summary>
        public decimal price_from { get; set; }
        public DateTime next_start_date { get; set; }
        public int seats_left { get; set; }
    }

    /// <summary>Trang chi tiết tour của khách.</summary>
    public class PublicTourDetailModel
    {
        public string tour_id { get; set; }
        public string tour_name { get; set; }
        public string location { get; set; }
        public string description { get; set; }
        public int duration_days { get; set; }
        public decimal? latitude { get; set; }
        public decimal? longitude { get; set; }
        /// <summary>null nếu chưa có đánh giá nào.</summary>
        public decimal? average_rating { get; set; }
        public int review_count { get; set; }
        public List<PublicImageModel> listjson_images { get; set; }
        public List<PublicItineraryModel> listjson_itineraries { get; set; }
        public List<PublicDepartureModel> listjson_departures { get; set; }
        public List<PublicReviewModel> listjson_reviews { get; set; }
    }

    public class PublicImageModel
    {
        public string image_url { get; set; }
    }

    public class PublicItineraryModel
    {
        public int day_number { get; set; }
        public string title { get; set; }
        public string activities { get; set; }
        public string place_name { get; set; }
        public decimal? latitude { get; set; }
        public decimal? longitude { get; set; }
    }

    public class PublicDepartureModel
    {
        public string departure_id { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public decimal adult_price { get; set; }
        public decimal child_price { get; set; }
        public int seats_left { get; set; }
    }

    public class PublicReviewModel
    {
        public string full_name { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }
        public string reply { get; set; }
        public DateTime created_at { get; set; }
    }

    public class PublicTourSearchModel : IValidatableObject
    {
        private const double MaxPrice = 999_999_999_999;

        [Range(1, 100000, ErrorMessage = "Số trang không hợp lệ.")]
        public int page { get; set; } = 1;

        [Range(1, 50, ErrorMessage = "Mỗi trang từ 1 đến 50 tour.")]
        public int pageSize { get; set; } = 12;

        /// <summary>Địa điểm hoặc tên tour, có dấu hay không dấu đều được.</summary>
        [StringLength(200, ErrorMessage = "Từ khóa tối đa 200 ký tự.")]
        public string keyword { get; set; }

        [Range(0, MaxPrice, ErrorMessage = "Giá thấp nhất không hợp lệ.")]
        public decimal? price_from { get; set; }

        [Range(0, MaxPrice, ErrorMessage = "Giá cao nhất không hợp lệ.")]
        public decimal? price_to { get; set; }

        /// <summary>Chỉ lấy chuyến đi từ ngày này trở đi.</summary>
        public DateTime? start_from { get; set; }

        [RegularExpression("^(price_asc|price_desc)?$", ErrorMessage = "Cách sắp xếp không hợp lệ.")]
        public string sort { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (price_from > price_to)
                yield return new ValidationResult("Giá cao nhất phải lớn hơn giá thấp nhất.", new[] { nameof(price_to) });
        }
    }
}
