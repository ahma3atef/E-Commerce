using Revision.API.DTOs;
using Revision.API.Models;

namespace Revision.API.Interfaces
{
    public interface IUserService
    {
        public Task Add(User user);
        public Task<User?> GetByEmail(string email);
        public Task<User?> GetById(int id);
        public Task<User?> Update(User user);
        public Task<bool> Delete(int id);

        public Task<UserProfileDto> GetProfile(int userId);
        public Task<UserProfileDto> UpdateProfile(int userId, UpdateUserProfileDto profileDto);
        public Task UpdatePassword(int userId, UpdateUserPasswordDto passwordDto);
    }
}