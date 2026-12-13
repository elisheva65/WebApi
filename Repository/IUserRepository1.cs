//using Entity;
using Repository.Models;

namespace Repository
{
    public interface IUserRepository1
    {
        Task<User> AddUser(User user);
        Task<User> GetById(int id);
        Task<User> login(UserLogin loginuser);
        Task UpdateUser(int id, User updateuser);
    }
}