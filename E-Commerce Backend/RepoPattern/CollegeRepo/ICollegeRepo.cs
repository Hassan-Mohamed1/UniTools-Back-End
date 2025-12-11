using E_Commerce_Backend.Dtos;

namespace E_Commerce_Backend.RepoPattern.CollegeRepo
{
    public interface ICollegeRepo
    {
        public void AddCollege(CollegeDto dto);
        public CollegeDto GetCollege(int id);
        public void UpdateCollege(int id, CollegeDto dto);
        public void DeleteCollege(int id);
        public List<CollegeDto> GetAllColleges();
    }
}
