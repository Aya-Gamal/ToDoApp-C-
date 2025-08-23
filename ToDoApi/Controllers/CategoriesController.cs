using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;
using ToDoAPP.shared.models;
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
        [HttpGet(template: "")]
       public IActionResult GetCategories()
        {
            var result = new ViewResultModel<List<Category>>();
            try
            {
                var categories = _categoryService.GetCategories();
                result.Success = true;
                result.Message = "Done";
                result.Data = categories;

                return Ok(result);
            }
            catch (Exception ex) {
                result.Success = false;
                result.Message = ex.Message;
                return BadRequest(result);
            }
        }

        [HttpGet(template: "{categoryId}")]
        public IActionResult GetCategoryById([FromRoute]int categoryId)
        {
            var result = new ViewResultModel<Category>();
            try
            {

                var category = _categoryService.GetCategory(categoryId);

                result.Success = category != null;
                result.Message = category != null ? "Done" : "No Data Found";
                result.Data = category;

                if(result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return NotFound(result);
                }

            }
            catch(Exception ex)
            {
                result.Success = false;
                result.Message = ex.Message;
                return BadRequest(result);
            }
        }

        [HttpPost]
        public IActionResult AddCategory([FromBody]CategoryDto data)
        {
            try
            {
                var newCate = _categoryService.Add(data);
                if (newCate != null)
                {
                    return Ok(new ViewResultModel<Category>
                    {
                        Success = true,
                        Message = "Add New Category Done",
                        Data = newCate
                    }); 
                }
                else
                {
                    return BadRequest(new ViewResultModel<Category>
                    {
                        Success = false,
                        Message = "There is error occured"
                    });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
            
        }

        [HttpPut (template: "{id}")]
        public IActionResult UpdataCategory([FromRoute]int id, [FromBody]CategoryDto data)
        {
            if (id == default)
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message =  "Id is required"
                });
            try
            {
                var category = _categoryService.Update(id, data);
                if(category != null)
                {
                    return Ok(new ViewResultModel<Category>
                    {
                        Success = true,
                        Message = "Done",
                        Data = category
                    });
                }
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message = "Faild to update"
                });
            }
            catch(Exception ex)
            {
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpDelete (template: "{id}")]
        public IActionResult DeleteCategory([FromRoute] int id)
        {
            if (id == default)
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message = "Id is required"
                });
            try
            {
                var category = _categoryService.Delete(id);
                if (category != null)
                {
                    return Ok(new ViewResultModel<Category>
                    {
                        Success = true,
                        Message = "Done",
                        Data = category
                    });
                }
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message = "Faild to Delete"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new ViewResultModel<Category>
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

    }
}
