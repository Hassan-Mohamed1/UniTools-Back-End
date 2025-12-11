using E_Commerce_Backend.Dtos;

namespace E_Commerce_Backend.RepoPattern.ToolRepo
{
    public interface IToolRepo
    {
        public void AddToolsRange(List<ToolsDto> dtos);
        public void AddTool(ToolsDto dto);
        public void AddToolsWithRelatedData(ToolsWithRelatedData dto);
        public List<ToolsDto> GetAllTools();
        public List<ToolsWithRelatedData> GetToolsWithRelatedData();
        public ToolsDto GetToolById(int id);
        public ToolsWithRelatedData GetToolWithRelatedDataById(int id);
        public void DeleteTool(int id);
        public void UpdateTool(int id, ToolsDto dto);
    }
}
