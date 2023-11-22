using Agrin2.Data;
using DGS.Core.DomainModels.Chat;
using DGS.Core.Services.Chat;

namespace DGS.Infrastructure.Services.Chat
{
    public class ConversationDetailService : Repository<ConversationDetail>, IConversationDetailService
    {
        public ConversationDetailService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
