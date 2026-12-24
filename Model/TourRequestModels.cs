using System.ComponentModel.DataAnnotations;

namespace Model
{
    public class TourImageModel
    {
        public string image_id { get; set; }

        [Required(ErrorMessage = "Thiếu đường dẫn ảnh.")]
        [RegularExpression(@"^/(uploads|images)/[\w/-]+\.(jpg|png|webp)$", ErrorMessage = "Ảnh phải được tải lên từ trang này.")]
        public string image_url { get; set; }

        /// <summary>0 là ảnh bìa. BLL tự đánh số theo thứ tự gửi lên.</summary>
        public int sort_order { get; set; }
    }

    /// <summary>Dữ liệu thêm và sửa tour. Thêm mới thì bỏ trống tour_id.</summary>
    public class SaveTourModel : IValidatableObject
    {
        public string tour_id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã tour.")]
        [RegularExpression("^[A-Za-z0-9-]{3,20}$", ErrorMessage = "Mã tour từ 3 đến 20 ký tự, chỉ gồm chữ không dấu, số và dấu gạch ngang.")]
        public string tour_code { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên tour."), StringLength(200, ErrorMessage = "Tên tour tối đa 200 ký tự.")]
        public string tour_name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa điểm."), StringLength(150, ErrorMessage = "Địa điểm tối đa 150 ký tự.")]
        public string location { get; set; }

        [StringLength(5000, ErrorMessage = "Mô tả tối đa 5000 ký tự.")]
        public string description { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số ngày."), Range(1, 60, ErrorMessage = "Số ngày từ 1 đến 60.")]
        public int? duration_days { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số chỗ."), Range(1, 1000, ErrorMessage = "Số chỗ từ 1 đến 1000.")]
        public int? default_capacity { get; set; }

        [Range(-90, 90, ErrorMessage = "Vĩ độ từ -90 đến 90.")]
        public decimal? latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Kinh độ từ -180 đến 180.")]
        public decimal? longitude { get; set; }

        public bool is_template { get; set; }

        [MaxLength(10, ErrorMessage = "Mỗi tour tối đa 10 ảnh.")]
        public List<TourImageModel> listjson_images { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (latitude.HasValue != longitude.HasValue)
                yield return new ValidationResult("Nhập đủ cả vĩ độ và kinh độ, hoặc bỏ trống cả hai.",
                    new[] { latitude.HasValue ? nameof(longitude) : nameof(latitude) });
        }
    }

    public class TourSearchModel
    {
        [Range(1, 100000, ErrorMessage = "Số trang không hợp lệ.")]
        public int page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Mỗi trang từ 1 đến 100 dòng.")]
        public int pageSize { get; set; } = 20;

        /// <summary>Tên, địa điểm hoặc mã tour; gõ có dấu hay không dấu đều được.</summary>
        [StringLength(200, ErrorMessage = "Từ khóa tối đa 200 ký tự.")]
        public string keyword { get; set; }
        public string status { get; set; }
        /// <summary>Bỏ trống là lấy cả tour thường và tour mẫu.</summary>
        public bool? is_template { get; set; }
    }

    public class SetTourStatusModel
    {
        [Required(ErrorMessage = "Thiếu mã tour.")]
        public string tour_id { get; set; }

        [Required(ErrorMessage = "Thiếu trạng thái.")]
        [RegularExpression("^(Published|Hidden)$", ErrorMessage = "Chỉ chuyển được sang Đang mở bán hoặc Đã ẩn.")]
        public string status { get; set; }
    }

    public class DeleteTourModel
    {
        [Required(ErrorMessage = "Thiếu mã tour.")]
        public string tour_id { get; set; }
    }

    /// <summary>Lưu toàn bộ lịch trình; thứ tự trong danh sách là thứ tự ngày.</summary>
    public class SaveItineraryModel
    {
        [Required(ErrorMessage = "Thiếu mã tour.")]
        public string tour_id { get; set; }

        [Required(ErrorMessage = "Thiếu lịch trình."), MaxLength(60, ErrorMessage = "Lịch trình tối đa 60 ngày.")]
        public List<SaveItineraryDayModel> listjson_itineraries { get; set; }
    }

    public class SaveItineraryDayModel : IValidatableObject
    {
        // Hai trường này BLL tự điền
        public string itinerary_id { get; set; }
        public int day_number { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tiêu đề."), StringLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
        public string title { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập hoạt động trong ngày."), StringLength(5000, ErrorMessage = "Hoạt động tối đa 5000 ký tự.")]
        public string activities { get; set; }

        [StringLength(150, ErrorMessage = "Tên địa điểm tối đa 150 ký tự.")]
        public string place_name { get; set; }

        [Range(-90, 90, ErrorMessage = "Vĩ độ từ -90 đến 90.")]
        public decimal? latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Kinh độ từ -180 đến 180.")]
        public decimal? longitude { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (latitude.HasValue != longitude.HasValue)
                yield return new ValidationResult("Tọa độ phải đủ cả vĩ độ và kinh độ.", new[] { nameof(latitude) });
        }
    }

    /// <summary>Thêm chuyến thì cần tour_id, sửa chuyến thì cần departure_id.</summary>
    public class SaveDepartureModel
    {
        public string departure_id { get; set; }
        public string tour_id { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày đi.")]
        public DateTime? start_date { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số chỗ."), Range(1, 1000, ErrorMessage = "Số chỗ từ 1 đến 1000.")]
        public int? capacity { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá người lớn."), Range(1000, 1_000_000_000, ErrorMessage = "Giá người lớn từ 1.000 đ đến 1 tỷ đồng.")]
        public decimal? adult_price { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá trẻ em."), Range(0, 1_000_000_000, ErrorMessage = "Giá trẻ em từ 0 đ đến 1 tỷ đồng.")]
        public decimal? child_price { get; set; }
    }

    public class SetDepartureStatusModel
    {
        [Required(ErrorMessage = "Thiếu mã chuyến.")]
        public string departure_id { get; set; }

        [Required(ErrorMessage = "Thiếu trạng thái.")]
        [RegularExpression("^(Open|Closed)$", ErrorMessage = "Chỉ chuyển được sang Nhận khách hoặc Ngừng nhận.")]
        public string status { get; set; }
    }

    public class DeleteDepartureModel
    {
        [Required(ErrorMessage = "Thiếu mã chuyến.")]
        public string departure_id { get; set; }
    }
}
