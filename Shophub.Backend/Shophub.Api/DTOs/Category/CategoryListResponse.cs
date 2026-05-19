namespace Shophub.Api.DTOs.Category;

public class CategoryListResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<CategoryResponse> Data { get; set; } = [];
}
