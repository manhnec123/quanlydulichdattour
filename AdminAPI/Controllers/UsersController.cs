using BLL;
using Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Model;

namespace AdminAPI.Controllers
{
    /// <summary>Quản lý tài khoản, chỉ Admin.</summary>
    [Authorize(Roles = Role.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserBusiness _userBusiness;

        public UsersController(IUserBusiness userBusiness)
        {
            _userBusiness = userBusiness;
        }

        [Route("search")]
        [HttpPost]
        public ResponseModel Search([FromBody] UserSearchModel model)
        {
            var data = _userBusiness.Search(model.page, model.pageSize, out long total, model.keyword, model.role);
            return new ResponseModel { TotalItems = total, Page = model.page, PageSize = model.pageSize, Data = data };
        }

        [Route("get-by-id/{id}")]
        [HttpGet]
        public IActionResult GetDatabyID(string id)
        {
            var user = _userBusiness.GetDatabyID(id);
            return user == null ? NotFound(new { message = "Không tìm thấy tài khoản." }) : Ok(user);
        }

        [Route("create-user")]
        [HttpPost]
        public UserModel CreateUser([FromBody] CreateUserModel model)
        {
            return _userBusiness.Create(model);
        }

        [Route("set-role")]
        [HttpPost]
        public UserModel SetRole([FromBody] SetRoleModel model)
        {
            return _userBusiness.SetRole(User.GetUserId(), model);
        }

        [Route("set-lock")]
        [HttpPost]
        public UserModel SetLock([FromBody] SetLockModel model)
        {
            return _userBusiness.SetLock(User.GetUserId(), model);
        }
    }
}
