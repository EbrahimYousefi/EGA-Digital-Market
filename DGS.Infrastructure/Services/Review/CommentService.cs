using Agrin2.Data;
using DGS.Core.DomainModels.Review;
using DGS.Core.Services.Review;

namespace DGS.Infrastructure.Services.Review
{
    public class CommentService : Repository<Comment>, ICommentService
    {
        public CommentService(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
