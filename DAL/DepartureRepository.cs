using DAL.Helper;
using Model;

namespace DAL
{
    public class DepartureRepository : RepositoryBase, IDepartureRepository
    {
        public DepartureRepository(IDatabaseHelper dbHelper) : base(dbHelper) { }

        public List<DepartureModel> GetByTour(string tourId)
        {
            return Query("sp_departure_get_by_tour", "@tour_id", tourId).ConvertTo<DepartureModel>();
        }

        public bool Create(SaveDepartureModel model)
        {
            return Execute("sp_departure_create",
                "@departure_id", model.departure_id,
                "@tour_id", model.tour_id,
                "@start_date", model.start_date,
                "@capacity", model.capacity,
                "@adult_price", model.adult_price,
                "@child_price", model.child_price);
        }

        public bool Update(SaveDepartureModel model)
        {
            return Execute("sp_departure_update",
                "@departure_id", model.departure_id,
                "@start_date", model.start_date,
                "@capacity", model.capacity,
                "@adult_price", model.adult_price,
                "@child_price", model.child_price);
        }

        public bool SetStatus(string id, string status)
        {
            return Execute("sp_departure_set_status", "@departure_id", id, "@status", status);
        }

        public bool Delete(string id)
        {
            return Execute("sp_departure_delete", "@departure_id", id);
        }
    }
}
