using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ProductDto(string name, int price, string description, string imgUrl);
   
}
