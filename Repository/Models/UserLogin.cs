using System.ComponentModel.DataAnnotations;

namespace Repository.Models
{
    public class UserLogin
    {
        public string password { get; set; }

        [EmailAddress]

        public string email { get; set; }
    }
}
