namespace Shophub.Api.DTOs.Category
{
    public class CategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public int? ParentCategoryId { get; set; }
        public string? Description { get; set; } = string.Empty;
    }
}