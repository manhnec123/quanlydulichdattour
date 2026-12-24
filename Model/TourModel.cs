namespace Model
{
    /// <summary>Tour trả ra từ API. Mỗi API chỉ điền các trường cần dùng.</summary>
    public class TourModel
    {
        public string tour_id { get; set; }
        public string tour_code { get; set; }
        public string tour_name { get; set; }
        public string location { get; set; }
        public string description { get; set; }
        public int duration_days { get; set; }
        public int default_capacity { get; set; }
        public decimal? latitude { get; set; }
        public decimal? longitude { get; set; }
        /// <summary>Draft (nháp), Published (đang mở bán), Hidden (đã ẩn).</summary>
        public string status { get; set; }
        public bool is_template { get; set; }
        public string cloned_from_id { get; set; }
        public DateTime created_at { get; set; }
        public string cover_url { get; set; }
        /// <summary>Số chuyến còn mở, chưa khởi hành.</summary>
        public int open_departures { get; set; }
        public List<TourImageModel> listjson_images { get; set; }
        public List<ItineraryModel> listjson_itineraries { get; set; }
    }

    /// <summary>Một ngày trong lịch trình.</summary>
    public class ItineraryModel
    {
        public string itinerary_id { get; set; }
        public int day_number { get; set; }
        public string title { get; set; }
        public string activities { get; set; }
        public string place_name { get; set; }
        public decimal? latitude { get; set; }
        public decimal? longitude { get; set; }
    }

    /// <summary>Một chuyến khởi hành, có giá và số chỗ riêng.</summary>
    public class DepartureModel
    {
        public string departure_id { get; set; }
        public string tour_id { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public int capacity { get; set; }
        /// <summary>Số chỗ đang giữ và đã bán.</summary>
        public int seats_taken { get; set; }
        public int seats_left { get; set; }
        public decimal adult_price { get; set; }
        public decimal child_price { get; set; }
        /// <summary>Open, Closed, Cancelled, Completed.</summary>
        public string status { get; set; }
    }
}
