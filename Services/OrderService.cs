using Repository;
using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class OrderService : IOrderService
    {
        IOrderRepository repository;

        public OrderService(IOrderRepository repository)
        {
            this.repository = repository;
        }
        public async Task<Order> AddOrder(Order order)
        {
            return await repository.AddOrder(order);
        }
        public async Task<Order> GetOrderById(int id)
        {
            return await repository.GetOrderById(id);
        }
    }
}
