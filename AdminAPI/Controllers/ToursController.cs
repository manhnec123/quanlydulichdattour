using BLL;
using Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace AdminAPI.Controllers
{
    /// <summary>Quản lý tour, dành cho nhân viên và Admin.</summary>
    [Authorize(Roles = Role.StaffOrAdmin)]
    [ApiController]
    [Route("api/[controller]")]
    public class ToursController : ControllerBase
    {
        private readonly ITourBusiness _tourBusiness;
        private readonly IWebHostEnvironment _environment;

        public ToursController(ITourBusiness tourBusiness, IWebHostEnvironment environment)
        {
            _tourBusiness = tourBusiness;
            _environment = environment;
        }

        [Route("search")]
        [HttpPost]
        public ResponseModel Search([FromBody] TourSearchModel model)
        {
            var data = _tourBusiness.Search(model.page, model.pageSize, out long total, model.keyword, model.status, model.is_template);
            return new ResponseModel { TotalItems = total, Page = model.page, PageSize = model.pageSize, Data = data };
        }

        [Route("get-by-id/{id}")]
        [HttpGet]
        public IActionResult GetDatabyID(string id)
        {
            var tour = _tourBusiness.GetDatabyID(id);
            return tour == null ? NotFound(new { message = "Không tìm thấy tour." }) : Ok(tour);
        }

        [Route("create-tour")]
        [HttpPost]
        public TourModel CreateTour([FromBody] SaveTourModel model)
        {
            return _tourBusiness.Create(model, User.GetUserId());
        }

        [Route("update-tour")]
        [HttpPost]
        public TourModel UpdateTour([FromBody] SaveTourModel model)
        {
            return _tourBusiness.Update(model);
        }

        /// <summary>Lưu lại toàn bộ lịch trình của tour.</summary>
        [Route("save-itinerary")]
        [HttpPost]
        public TourModel SaveItinerary([FromBody] SaveItineraryModel model)
        {
            return _tourBusiness.SaveItinerary(model);
        }

        /// <summary>Mở bán (Published) hoặc ẩn (Hidden).</summary>
        [Route("set-status")]
        [HttpPost]
        public TourModel SetStatus([FromBody] SetTourStatusModel model)
        {
            return _tourBusiness.SetStatus(model.tour_id, model.status);
        }

        [Route("delete-tour")]
        [HttpPost]
        public IActionResult DeleteTour([FromBody] DeleteTourModel model)
        {
            _tourBusiness.Delete(model.tour_id);
            return Ok(new { message = "Đã xóa tour." });
        }

        /// <summary>Tải một ảnh lên, trả về đường dẫn để gửi kèm khi lưu tour.</summary>
        [Route("upload")]
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            return Ok(new { image_url = await ImageStore.SaveAsync(file, _environment) });
        }
    }
}
