using Agrin2.Data;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;

namespace DGS.Infrastructure.Services.Sale
{
    public class OrderItemService : Repository<OrderItem>, IOrderItemService
    {
        public OrderItemService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}