using E_Commerce_Backend.AppDbContext;
using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce_Backend.RepoPattern.ToolRepo
{
    public class ToolRepo:IToolRepo
    {
        private readonly dbcontext _context;
        public ToolRepo(dbcontext context)
        {
            _context = context;
        }
        public void AddToolsRange(List<ToolsDto> dtos)
        {
            var toolsList = dtos.Select(dto => new Tools
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId
            }).ToList();

            _context.Tools.AddRange(toolsList);
            _context.SaveChanges();
        }
        public void AddTool(ToolsDto dto)
        {
            var tool = new Tools
            {
                Description = dto.Description,
                Price = dto.Price,  
                ImageUrl = dto.ImageUrl,
                CategoryId = dto.CategoryId,
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,                
            };
            _context.Tools.Add(tool);
            _context.SaveChanges();
        }
        public void AddToolsWithRelatedData(ToolsWithRelatedData dto)
        {
            var tool = new Tools
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
                Description = dto.Description,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl,

                Category = new ToolCategory
                {
                    NameAr = dto.Category.NameAr,
                    NameEn = dto.Category.NameEn,

                    College = new College
                    {
                        NameAr = dto.Category.College.NameAr,
                        NameEn = dto.Category.College.NameEn
                    }
                }
            };

            _context.Tools.Add(tool);
            _context.SaveChanges();
        }
        public List<ToolsDto> GetAllTools()
        {
            var tools = _context.Tools
                .Select(t => new ToolsDto
                {
                    NameEn = t.NameEn,
                    NameAr = t.NameAr,
                    Description = t.Description,
                    Price = t.Price,
                    ImageUrl = t.ImageUrl,
                    CategoryId = t.CategoryId
                })
                .ToList();

            return tools;
        }
        public List<ToolsWithRelatedData> GetToolsWithRelatedData()
        {
            var tools = _context.Tools
                .Include(t => t.Category)
                    .ThenInclude(c => c.College)
                .Select(t => new ToolsWithRelatedData
                {
                    NameEn = t.NameEn,
                    NameAr = t.NameAr,
                    Description = t.Description,
                    Price = t.Price,
                    ImageUrl = t.ImageUrl,

                    Category = new CategoryWithCollege
                    {
                        NameEn = t.Category.NameEn,
                        NameAr = t.Category.NameAr,

                        College = new CollegeDto
                        {
                            NameEn = t.Category.College.NameEn,
                            NameAr = t.Category.College.NameAr
                        }
                    }
                })
                .ToList();

            return tools;
        }
        public ToolsDto GetToolById(int id)
        {
            var tool = _context.Tools.FirstOrDefault(x => x.ToolsId == id);

            if (tool == null)
                return null;

            return new ToolsDto
            {
                NameEn = tool.NameEn,
                NameAr = tool.NameAr,
                Description = tool.Description,
                Price = tool.Price,
                ImageUrl = tool.ImageUrl,
                CategoryId = tool.CategoryId
            };
        }
        public ToolsWithRelatedData GetToolWithRelatedDataById(int id)
        {
            var tool = _context.Tools
                .Include(t => t.Category)
                    .ThenInclude(c => c.College)
                .FirstOrDefault(t => t.ToolsId == id);

            if (tool == null)
                return null;

            return new ToolsWithRelatedData
            {
                NameEn = tool.NameEn,
                NameAr = tool.NameAr,
                Description = tool.Description,
                Price = tool.Price,
                ImageUrl = tool.ImageUrl,

                Category = new CategoryWithCollege
                {
                    NameEn = tool.Category.NameEn,
                    NameAr = tool.Category.NameAr,

                    College = new CollegeDto
                    {
                        NameEn = tool.Category.College.NameEn,
                        NameAr = tool.Category.College.NameAr
                    }
                }
            };
        }
        public void DeleteTool(int id)
        {
            var tool = _context.Tools.FirstOrDefault(x => x.ToolsId == id);
            if (tool != null)
            {
                _context.Tools.Remove(tool);
                _context.SaveChanges();
            }
        }
        public void UpdateTool(int id, ToolsDto dto)
        {
            var tool = _context.Tools.FirstOrDefault(x => x.ToolsId == id);
            if (tool != null)
            {
                tool.Price = dto.Price;
                tool.ImageUrl = dto.ImageUrl;
                tool.NameEn = dto.NameEn;
                tool.Description = dto.Description;
                tool.NameAr = dto.NameAr;
                tool.CategoryId = dto.CategoryId;

                _context.SaveChanges();
            }
        }


    }
}
