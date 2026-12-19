using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record UserLoginDto([EmailAddress] string Email, [Required] string Password);
    
}
