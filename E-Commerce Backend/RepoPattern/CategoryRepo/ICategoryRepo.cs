using E_Commerce_Backend.Dtos;

namespace E_Commerce_Backend.RepoPattern.CategoryRepo
{
    public interface ICategoryRepo
    {
        public void AddCategory(CategoryDto dto);
        public CategoryDto GetCategory(int id);
        public List<CategoryDto> GetCategories();
        public void UpdateCategory(int id,CategoryDto dto);
        public void DeleteCategory(int id);
    }
}
