using E_Commerce_Backend.AppDbContext;
using E_Commerce_Backend.Dtos;
using E_Commerce_Backend.Models;

namespace E_Commerce_Backend.RepoPattern.CollegeRepo
{
    public class CollegeRepo:ICollegeRepo
    {
        private readonly dbcontext _context;
        public CollegeRepo(dbcontext context)
        {
            _context = context;
        }
        public void AddCollege(CollegeDto dto)
        {
            var College = new College
            {
                NameAr = dto.NameAr,
                NameEn = dto.NameEn,
            };
            _context.colleges.Add(College);
            _context.SaveChanges();
        }
        public CollegeDto GetCollege(int id)
        {
            var college = _context.colleges.FirstOrDefault(x=>x.CollegeId == id);
            if(college != null)
            {
                return new CollegeDto
                {
                    NameAr = college.NameAr,
                    NameEn = college.NameEn,
                };
            }
            return null;
        }
        public void UpdateCollege(int id, CollegeDto dto)
        {
            var college = _context.colleges.FirstOrDefault(x=>x.CollegeId == id);  
            if(college != null)
            {
                college.NameAr = dto.NameAr;
                college.NameEn = dto.NameEn;

                _context.SaveChanges();
            }
        }
        public void DeleteCollege(int id)
        {
            var college = _context.colleges.FirstOrDefault(x=>x.CollegeId==id);
            if(college != null)
            {
                _context.colleges.Remove(college);  
                _context.SaveChanges();
            }
        }
        public List<CollegeDto> GetAllColleges()
        {
            return _context.colleges
                .Select(c => new CollegeDto
                {
                    NameEn = c.NameEn,
                    NameAr = c.NameAr
                }).ToList();
        }
    }
}
