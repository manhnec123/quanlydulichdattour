using DAL;
using Model;

namespace BLL
{
    public class DepartureBusiness : IDepartureBusiness
    {
        private readonly IDepartureRepository _res;

        public DepartureBusiness(IDepartureRepository res)
        {
            _res = res;
        }

        public List<DepartureModel> GetByTour(string tourId)
        {
            return _res.GetByTour(tourId);
        }

        public bool Create(SaveDepartureModel model)
        {
            model.departure_id = Guid.NewGuid().ToString();
            return _res.Create(model);
        }

        public bool Update(SaveDepartureModel model)
        {
            return _res.Update(model);
        }

        public bool SetStatus(string id, string status)
        {
            return _res.SetStatus(id, status);
        }

        public bool Delete(string id)
        {
            return _res.Delete(id);
        }
    }
}
