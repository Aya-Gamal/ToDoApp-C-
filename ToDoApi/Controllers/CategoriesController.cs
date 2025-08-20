using Microsoft.AspNetCore.Mvc;
using ToDoAPP.shared.services;

namespace ToDoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryServic)
        {
            _categoryService = categoryServic;
        }
        [HttpGet(template: "all-categories")]
       public IActionResult GetCategories()
        {
            try
            {
                var categories = _categoryService.GetCategories();
                return Ok(categories);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet(template: "{categoryId}")]
        public IActionResult GetCategoryById([FromRoute]int categoryId)
        {
            try
            {
                var category = _categoryService.GetCategory(categoryId);

                return Ok(category);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
