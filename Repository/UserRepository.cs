using Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Repository
{
    public class UserRepository : IUserRepository
    {
        _8966_shopContext _context;
        public UserRepository(_8966_shopContext context)
        {
            _context = context;
        }
        public async Task<User> AddUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User> login(UserLogin loginuser)
        {
            //User user= await _context.Users.FirstOrDefaultAsync(u => u.Email == loginuser.email && u.Password == loginuser.password);
            //return user;
            // SQL Server compares text case-insensitively, so the exact password match is checked in memory.
            List<User> candidates = await _context.Users
                .Where(u => u.Email == loginuser.email && u.Password == loginuser.password)
                .ToListAsync();
            return candidates.FirstOrDefault(u => string.Equals(u.Password, loginuser.password, StringComparison.Ordinal));
        }
        public async Task UpdateUser(int id, User updateuser)
        {
            _context.Users.Update(updateuser);
            await _context.SaveChangesAsync();
        }
        public async Task<User> GetById(int id)
        {

            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        }

    }
}
