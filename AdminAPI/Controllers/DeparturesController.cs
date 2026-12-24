using BLL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace AdminAPI.Controllers
{
    /// <summary>Chuyến khởi hành: ngày đi, số chỗ, giá người lớn và trẻ em.</summary>
    [Authorize(Roles = Role.StaffOrAdmin)]
    [ApiController]
    [Route("api/[controller]")]
    public class DeparturesController : ControllerBase
    {
        private readonly IDepartureBusiness _departureBusiness;

        public DeparturesController(IDepartureBusiness departureBusiness)
        {
            _departureBusiness = departureBusiness;
        }

        [Route("get-by-tour/{tourId}")]
        [HttpGet]
        public List<DepartureModel> GetByTour(string tourId)
        {
            return _departureBusiness.GetByTour(tourId);
        }

        [Route("create-departure")]
        [HttpPost]
        public IActionResult CreateDeparture([FromBody] SaveDepartureModel model)
        {
            _departureBusiness.Create(model);
            return Ok(new { message = "Đã thêm chuyến.", model.departure_id });
        }

        [Route("update-departure")]
        [HttpPost]
        public IActionResult UpdateDeparture([FromBody] SaveDepartureModel model)
        {
            _departureBusiness.Update(model);
            return Ok(new { message = "Đã lưu chuyến." });
        }

        /// <summary>Open: nhận khách. Closed: ngừng nhận khách.</summary>
        [Route("set-status")]
        [HttpPost]
        public IActionResult SetStatus([FromBody] SetDepartureStatusModel model)
        {
            _departureBusiness.SetStatus(model.departure_id, model.status);
            return Ok(new { message = model.status == "Open" ? "Chuyến đã nhận khách trở lại." : "Chuyến đã ngừng nhận khách." });
        }

        [Route("delete-departure")]
        [HttpPost]
        public IActionResult DeleteDeparture([FromBody] DeleteDepartureModel model)
        {
            _departureBusiness.Delete(model.departure_id);
            return Ok(new { message = "Đã xóa chuyến." });
        }
    }
}
