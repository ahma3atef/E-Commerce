using Revision.API.DTOs;
using Revision.API.Models;

namespace Revision.API.Interfaces
{
    public interface ICategoryService
    {
        public Task<IEnumerable<ResponseCategoryDto>> GetAll();
        public Task<ResponseCategoryDto> GetById(int id);
        public Task Add(AddCategoryDto dto);
        public Task Update(int id, UpdateCategoryDto dto);
        public Task Delete(int id);
    }
}