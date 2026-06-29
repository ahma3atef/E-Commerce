namespace Revision.API.DTOs
{
    public class ResponseCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<ResponseProductDto> Products { get; set; }
    }
}
