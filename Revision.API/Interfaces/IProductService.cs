using Revision.API.DTOs;
using Revision.API.Models;

namespace Revision.API.Interfaces
{
    public interface IProductService
    {
        public Task<IEnumerable<ResponseProductDto>> GetAll();
        public Task<ResponseProductDto> GetById(int id);
        public Task Add(AddProductDto dto);
        public Task Update(int id, UpdateProductDto dto);
        public Task Delete(int id);
        Task<PagedResultDto<ResponseProductDto>> Search(ProductFilterDto filter);
    }
}
