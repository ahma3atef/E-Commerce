namespace Revision.API.DTOs
{
    public class ProductFilterDto
    {
        public string? Search { get; set; }         // partial match on product name
        public int? CategoryId { get; set; }         // exact match
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? SortBy { get; set; }           // "price_asc", "price_desc", "name", "newest"
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
