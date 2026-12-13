using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderDtoGet(int id,DateOnly date,int OrderSum, ICollection<OrderItemDtoG> Products, string userName);
    public record OrderDtoPost(int OrderId,DateOnly date, int OrderSum, int UserId, ICollection<OrderItemDtoP> Products);


}
