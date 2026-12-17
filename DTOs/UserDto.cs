using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record UserDtoPost([EmailAddress] string Email, [Required] string Password, [Required] string Name, [Required] string LastName);
    public record UserDtoGet(int Id, string Name, string LastName);

}
