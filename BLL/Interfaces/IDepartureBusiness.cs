using Model;

namespace BLL
{
    public interface IDepartureBusiness
    {
        List<DepartureModel> GetByTour(string tourId);
        bool Create(SaveDepartureModel model);
        bool Update(SaveDepartureModel model);
        bool SetStatus(string id, string status);
        bool Delete(string id);
    }
}
