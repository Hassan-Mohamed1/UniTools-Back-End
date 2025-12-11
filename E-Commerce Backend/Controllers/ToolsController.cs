using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.RepoPattern.ToolRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToolsController : ControllerBase
    {
        private readonly IToolRepo _repo;
        public ToolsController(IToolRepo repo)
        {
            _repo = repo;
        }
        [HttpPost("add-range")]
        public IActionResult AddToolsRange(List<ToolsDto> dtos)
        {
            _repo.AddToolsRange(dtos);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok("Added Tools Successfully");
        }
        [HttpPost("Add_Tool")]
        public IActionResult AddTool(ToolsDto dto)
        {
            _repo.AddTool(dto);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok("Added Tool Successfully");
        }
        [HttpPost("Add_Tools_With_Related_Data")]
        public IActionResult AddToolsWithRelatedData(ToolsWithRelatedData dto)
        {
            _repo.AddToolsWithRelatedData(dto);
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok("Data Added Successfully");
        }
        [HttpGet("GetAllTools")]
        public IActionResult GetAllTools()
        {
           var tools = _repo.GetAllTools();
            if(tools == null)
            {
                return NotFound();
            }
            else
                return Ok(tools);
        }
        [HttpGet("GetToolsWithRelatedData")]
        public IActionResult GetToolsWithRelatedData()
        {
            var tools = _repo.GetToolsWithRelatedData();
            if(tools == null)
            {
                return NotFound();
            }
            else
                return Ok(tools);
        }
        [HttpGet("GetToolById")]
        public IActionResult GetToolsById(int id)
        {
            var tool = _repo.GetToolById(id);
            if(tool == null)
            {
                return NotFound();
            }
            else
                return Ok(tool);
        }
        [HttpGet("GetToolWithRelatedDataById")]
        public IActionResult GetToolsWithRelatedDataById(int id)
        {
            var tool = _repo.GetToolWithRelatedDataById(id);
            if(tool == null)
            {
                return NotFound();
            }
            else
                return Ok(tool);
        }
        [HttpDelete("DeleteTool")]
        public IActionResult DeleteTool(int id)
        {
            _repo.DeleteTool(id);
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok();
        }
        [HttpPut("Update_Tool")]
        public IActionResult UpdateTool(int id, ToolsDto dto)
        {
            _repo.UpdateTool(id, dto);
            if(!ModelState.IsValid)
            {
                return BadRequest();
            }
            else
                return Ok("Updated Successfully");
        }
    }
}
