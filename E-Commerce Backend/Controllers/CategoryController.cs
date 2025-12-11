using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.RepoPattern.CategoryRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepo _repo;
        public CategoryController(ICategoryRepo repo)
        {
            _repo = repo;
        }
        [HttpPost]
        public IActionResult AddCategory(CategoryDto dto)
        {
            _repo.AddCategory(dto);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok();
        }
        [HttpGet("Get_Category")]
        public IActionResult GetCategory(int id)
        {
            var cat = _repo.GetCategory(id);
            if(cat == null)
            {
                return NotFound();
            }
            else
                return Ok(cat);
        }
        [HttpGet("Get_All_Category")]
        public IActionResult GetAllCategory()
        {
            var cat = _repo.GetCategories();
            if(cat == null)
            {
                return NotFound();
            }
            else
                return Ok(cat);
        }
        [HttpPut("Update_Category")]
        public IActionResult UpdateCategory(int id,CategoryDto dto)
        {
            _repo.UpdateCategory(id, dto);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            return Ok("Category Updated Successfully");
        }
        [HttpDelete("Delete_Category")]
        public IActionResult DeleteCategory(int id)
        {
            _repo.DeleteCategory(id);   
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            return Ok("Category Removed Successfully");
        }
    }
}
