using Microsoft.EntityFrameworkCore;
using Revision.API.Data;
using Revision.API.DTOs;
using Revision.API.Helpers;
using Revision.API.Interfaces;
using Revision.API.Models;

namespace Revision.API.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        public UserService(AppDbContext context)
        {
            _context = context;
        }
        public Task Add(User user)
        {
            if (user == null) {
                throw new ArgumentNullException("User cannot be null");
            }

            _context.Users.Add(user);
            return _context.SaveChangesAsync();
        }

        public async Task<UserProfileDto> GetProfile(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            return MappingEntities.Map<User, UserProfileDto>(user);
        }

        public async Task<UserProfileDto> UpdateProfile(int userId, UpdateUserProfileDto profileDto)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            var exsitingEmail = 
                await _context.Users.AnyAsync(u => u.Email == profileDto.Email && u.Id != userId);

            if (exsitingEmail)
                throw new InvalidOperationException($"Email {profileDto.Email} is already in use.");

            //MappingEtities.Map<profileDto, user>(profileDto);
            user.Name = profileDto.Name;
            user.Email = profileDto.Email;

            await _context.SaveChangesAsync();

            return MappingEntities.Map<User, UserProfileDto>(user);
        }

        public async Task UpdatePassword(int userId, UpdateUserPasswordDto passwordDto)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            bool currentPasswordValid = BCrypt.Net.BCrypt.Verify(passwordDto.CurrentPassword, user.PasswordHash);

            if (!currentPasswordValid)
                throw new InvalidOperationException("Current password is incorrect.");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(passwordDto.NewPassword);
            await _context.SaveChangesAsync();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public Task<User?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<User?> Update(User user)
        {
            throw new NotImplementedException();
        }
    }
}
