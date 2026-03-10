using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QebeleEShop.Application.CQRS.Categories.Command.Request;
using QebeleEShop.Application.CQRS.Categories.Query.Request;
using QebeleEShop.WebApi.Constants;

namespace QebeleEShop.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{UserRoles.Admin}")]
    public class CategoryController : BaseController
    {
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryCommandRequest request)
        {
            return Ok(await Sender.Send(request));
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategories([FromQuery] GetAllCategoryQueryRequest request)
        {
            return Ok(await Sender.Send(request));
        }
    }
}
