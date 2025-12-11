using E_Commerce_Backend.AppDbContext;
using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;

namespace E_Commerce_Backend.RepoPattern.CategoryRepo
{
    public class CategoryRepo:ICategoryRepo
    {
        private readonly dbcontext _context;
        public CategoryRepo(dbcontext context)
        {
            _context = context;
        }

        public void AddCategory(CategoryDto dto)
        {
            var categoryDto = new ToolCategory
            {
                NameAr = dto.NameAr,  
                NameEn = dto.NameEn,
                CollegeId = dto.CollegeId
            };
            _context.categories.Add(categoryDto);
            _context.SaveChanges();
        }
        public CategoryDto GetCategory(int id)
        {
            var cat = _context.categories.FirstOrDefault(x => x.ToolCategoryId == id);
            if (cat != null)
            {
                return new CategoryDto
                {
                    NameAr = cat.NameAr,
                    NameEn = cat.NameEn,
                    CollegeId = cat.CollegeId   
                };
            }
            return null;
        }
        public void UpdateCategory(int id, CategoryDto dto)
        {
            var cat = _context.categories.FirstOrDefault(x=>x.ToolCategoryId == id);
            if(cat != null)
            {
                cat.NameAr = dto.NameAr;
                cat.NameEn = dto.NameEn;
                cat.CollegeId = dto.CollegeId;

                _context.SaveChanges();
            }
        }
        public void DeleteCategory(int id)
        {
            var cat = _context.categories.FirstOrDefault(x=>x.ToolCategoryId==id);
            if (cat != null)
            {
                _context.categories.Remove(cat);
                _context.SaveChanges();
            }
        }
        public List<CategoryDto> GetCategories()
        {
            return _context.colleges.Select(x => new CategoryDto
            {
                CollegeId=x.CollegeId,
                NameAr = x.NameAr,  
                 NameEn = x.NameEn,
            }).ToList();
        }
    }
}
