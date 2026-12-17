using Entity;

namespace Services
{
    public interface IUserService
    {
        Task<User> AddUser(User user);
        Task<User> GetById(int id);
        Task<User> login(UserLogin loginuser);
        Task UpdateUser(int id, User updateUser);
    }
}