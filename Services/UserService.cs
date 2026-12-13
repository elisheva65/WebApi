using Repository;
//using Entity;
using Repository.Models;

namespace Services
{
    public class UserService : IUserService
    {
        IUserRepository1 repository;

        public UserService(IUserRepository1 repository)
        {
            this.repository = repository;
        }

        public async Task<User> AddUser(User user)
        {
            return await repository.AddUser(user);
        }
        public async Task<User> login(UserLogin loginuser)
        {
            return await repository.login(loginuser);
        }
        public async Task UpdateUser(int id, User updateUser)
        {
           await repository.UpdateUser(id, updateUser);
        }
        public async Task<User> GetById(int id)
        {
            return await repository.GetById(id);
        }


    }
}
