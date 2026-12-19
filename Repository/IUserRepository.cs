using Entity;

namespace Repository
{
    public interface IUserRepository
    {
        Task<User> AddUser(User user);
        Task<User> GetById(int id);
        Task<User> login(UserLogin loginuser);
        Task UpdateUser(int id, User updateuser);
    }
}