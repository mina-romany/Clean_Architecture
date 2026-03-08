namespace Application.DTOs.Common
{
    public class GetPaginatedRequestDto
    {
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? FilterBy { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = default;
    }
}