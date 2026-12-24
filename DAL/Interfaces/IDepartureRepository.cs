using Model;

namespace DAL
{
    public interface IDepartureRepository
    {
        List<DepartureModel> GetByTour(string tourId);
        bool Create(SaveDepartureModel model);
        bool Update(SaveDepartureModel model);
        bool SetStatus(string id, string status);
        bool Delete(string id);
    }
}
