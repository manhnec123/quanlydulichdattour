using Model;

namespace DAL
{
    public interface ITourRepository
    {
        List<PublicTourModel> SearchPublic(PublicTourSearchModel model, string keyword, out long total);
        PublicTourDetailModel GetPublic(string id);
        List<TourModel> Search(int pageIndex, int pageSize, out long total, string keyword, string status, bool? isTemplate);
        TourModel GetDatabyID(string id);
        bool Create(SaveTourModel model, string searchText, string createdBy);
        bool Update(SaveTourModel model, string searchText);
        bool SaveItinerary(SaveItineraryModel model);
        bool SetStatus(string id, string status);
        bool Delete(string id);
    }
}
