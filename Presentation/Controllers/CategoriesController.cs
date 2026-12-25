using Microsoft.AspNetCore.Mvc;
using Services.Contracts;


namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly IServiceManager _manager;

        public CategoriesController(IServiceManager manager)
        {
            _manager = manager;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategoriesAsync()
        {
            var categories= await _manager.CategoryService.GetAllCategoriesAsync(trackChanges: false);

            return Ok(categories);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryByIdAsync([FromRoute(Name = "id")] int id)
        {
            var categories= await _manager.CategoryService.GetCategoryByIdAsync(id, trackChanges: false); 

            return Ok(categories);
        }
    }
}
