using Agrin2.Data;
using DGS.Core.DomainModels.Chat;
using DGS.Core.Services.Chat;

namespace DGS.Infrastructure.Services.Chat
{
    public class ConversationService : Repository<Conversation>, IConversationService
    {
        public ConversationService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
