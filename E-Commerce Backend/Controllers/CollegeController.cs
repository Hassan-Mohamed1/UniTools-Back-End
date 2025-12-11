using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.RepoPattern.CollegeRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollegeController : ControllerBase
    {
        private readonly ICollegeRepo _repo;
        public CollegeController(ICollegeRepo repo)
        {
            _repo = repo;
        }
        [HttpPost]
        public IActionResult AddCollege(CollegeDto dto)
        {
            _repo.AddCollege(dto);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok("Collge Added Successfully");
        }
        [HttpGet("Get_College")]
        public IActionResult GetCollege(int id)
        {
           var college =  _repo.GetCollege(id);
            if(college == null)
            {
                return NotFound();
            }
            else
                return Ok(college);
        }
        [HttpGet("Get_All_Colleges")]
        public IActionResult GetAllColleges()
        { 
         var college = _repo.GetAllColleges();
            if(college == null)
            {
                return NotFound();
            }
            return Ok(college);
        }

        [HttpPut("Update_College")]
        public IActionResult UpdateCollege(int id , CollegeDto dto)
        {
            _repo.UpdateCollege(id, dto);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok();
        }
        [HttpDelete("Remove_College")]
        public IActionResult RemoveCollege(int id)
        {
            _repo.DeleteCollege(id);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok("College Removed Successfully");
        }
    }
}
