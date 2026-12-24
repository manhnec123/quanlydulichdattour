using DAL;
using Model;

namespace BLL
{
    public class TourBusiness : ITourBusiness
    {
        private readonly ITourRepository _res;

        public TourBusiness(ITourRepository res)
        {
            _res = res;
        }

        public List<PublicTourModel> SearchPublic(PublicTourSearchModel model, out long total)
        {
            return _res.SearchPublic(model, TextTool.ToSearchText(model.keyword), out total);
        }

        public PublicTourDetailModel GetPublic(string id)
        {
            return _res.GetPublic(id);
        }

        public List<TourModel> Search(int pageIndex, int pageSize, out long total, string keyword, string status, bool? isTemplate)
        {
            return _res.Search(pageIndex, pageSize, out total, TextTool.ToSearchText(keyword), status ?? "", isTemplate);
        }

        public TourModel GetDatabyID(string id)
        {
            return _res.GetDatabyID(id);
        }

        /// <summary>Tour mới luôn ở trạng thái nháp.</summary>
        public TourModel Create(SaveTourModel model, string createdBy)
        {
            model.tour_id = Guid.NewGuid().ToString();
            Normalize(model);
            _res.Create(model, GetSearchText(model), createdBy);
            return _res.GetDatabyID(model.tour_id);
        }

        public TourModel Update(SaveTourModel model)
        {
            Normalize(model);
            _res.Update(model, GetSearchText(model));
            return _res.GetDatabyID(model.tour_id);
        }

        public TourModel SaveItinerary(SaveItineraryModel model)
        {
            for (int i = 0; i < model.listjson_itineraries.Count; i++)
            {
                var day = model.listjson_itineraries[i];
                day.itinerary_id = Guid.NewGuid().ToString();
                day.day_number = i + 1;
                day.title = day.title.Trim();
                day.activities = day.activities.Trim();
            }
            _res.SaveItinerary(model);
            return _res.GetDatabyID(model.tour_id);
        }

        public TourModel SetStatus(string id, string status)
        {
            _res.SetStatus(id, status);
            return _res.GetDatabyID(id);
        }

        public bool Delete(string id)
        {
            return _res.Delete(id);
        }

        private static void Normalize(SaveTourModel model)
        {
            model.tour_code = model.tour_code.ToUpperInvariant();
            model.tour_name = model.tour_name.Trim();
            model.location = model.location.Trim();
            model.listjson_images ??= new List<TourImageModel>();
            for (int i = 0; i < model.listjson_images.Count; i++)
            {
                model.listjson_images[i].image_id = Guid.NewGuid().ToString();
                model.listjson_images[i].sort_order = i;
            }
        }

        private static string GetSearchText(SaveTourModel model) => TextTool.ToSearchText($"{model.tour_name} {model.location}");
    }
}
