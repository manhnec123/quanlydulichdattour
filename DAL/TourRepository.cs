using DAL.Helper;
using Model;

namespace DAL
{
    public class TourRepository : RepositoryBase, ITourRepository
    {
        public TourRepository(IDatabaseHelper dbHelper) : base(dbHelper) { }

        public List<PublicTourModel> SearchPublic(PublicTourSearchModel model, string keyword, out long total)
        {
            var table = Query("sp_tour_search_public",
                "@page_index", model.page,
                "@page_size", model.pageSize,
                "@keyword", keyword,
                "@price_from", model.price_from,
                "@price_to", model.price_to,
                "@start_from", model.start_from,
                "@sort", model.sort ?? "");
            total = GetTotal(table);
            return table.ConvertTo<PublicTourModel>();
        }

        public PublicTourDetailModel GetPublic(string id)
        {
            return Query("sp_tour_get_public", "@tour_id", id).ConvertTo<PublicTourDetailModel>().FirstOrDefault();
        }

        public List<TourModel> Search(int pageIndex, int pageSize, out long total, string keyword, string status, bool? isTemplate)
        {
            var table = Query("sp_tour_search",
                "@page_index", pageIndex,
                "@page_size", pageSize,
                "@keyword", keyword,
                "@status", status,
                "@is_template", isTemplate);
            total = GetTotal(table);
            return table.ConvertTo<TourModel>();
        }

        public TourModel GetDatabyID(string id)
        {
            return Query("sp_tour_get_by_id", "@tour_id", id).ConvertTo<TourModel>().FirstOrDefault();
        }

        public bool Create(SaveTourModel model, string searchText, string createdBy)
        {
            return Execute("sp_tour_create",
                "@tour_id", model.tour_id,
                "@tour_code", model.tour_code,
                "@tour_name", model.tour_name,
                "@location", model.location,
                "@search_text", searchText,
                "@description", model.description,
                "@duration_days", model.duration_days,
                "@default_capacity", model.default_capacity,
                "@latitude", model.latitude,
                "@longitude", model.longitude,
                "@is_template", model.is_template,
                "@created_by", createdBy,
                "@listjson_images", MessageConvert.SerializeObject(model.listjson_images));
        }

        public bool Update(SaveTourModel model, string searchText)
        {
            return Execute("sp_tour_update",
                "@tour_id", model.tour_id,
                "@tour_code", model.tour_code,
                "@tour_name", model.tour_name,
                "@location", model.location,
                "@search_text", searchText,
                "@description", model.description,
                "@duration_days", model.duration_days,
                "@default_capacity", model.default_capacity,
                "@latitude", model.latitude,
                "@longitude", model.longitude,
                "@is_template", model.is_template,
                "@listjson_images", MessageConvert.SerializeObject(model.listjson_images));
        }

        public bool SaveItinerary(SaveItineraryModel model)
        {
            return Execute("sp_itinerary_save",
                "@tour_id", model.tour_id,
                "@total_days", model.listjson_itineraries.Count,
                "@listjson_itineraries", MessageConvert.SerializeObject(model.listjson_itineraries));
        }

        public bool SetStatus(string id, string status)
        {
            return Execute("sp_tour_set_status", "@tour_id", id, "@status", status);
        }

        public bool Delete(string id)
        {
            return Execute("sp_tour_delete", "@tour_id", id);
        }
    }
}
