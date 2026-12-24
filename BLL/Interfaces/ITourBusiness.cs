using Model;

namespace BLL
{
    public interface ITourBusiness
    {
        List<PublicTourModel> SearchPublic(PublicTourSearchModel model, out long total);
        /// <returns>null nếu không có tour này hoặc tour không mở bán.</returns>
        PublicTourDetailModel GetPublic(string id);
        List<TourModel> Search(int pageIndex, int pageSize, out long total, string keyword, string status, bool? isTemplate);
        /// <returns>null nếu không có tour này.</returns>
        TourModel GetDatabyID(string id);
        TourModel Create(SaveTourModel model, string createdBy);
        TourModel Update(SaveTourModel model);
        TourModel SaveItinerary(SaveItineraryModel model);
        TourModel SetStatus(string id, string status);
        bool Delete(string id);
    }
}
