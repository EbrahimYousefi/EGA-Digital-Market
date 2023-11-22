using Agrin2.Entities;
using DGS.Core.DomainConfigurations.Balance;
using DGS.Core.DomainConfigurations.Blogs;
using DGS.Core.DomainConfigurations.Chat;
using DGS.Core.DomainConfigurations.Commudity;
using DGS.Core.DomainConfigurations.Communication;
using DGS.Core.DomainConfigurations.Review;
using DGS.Core.DomainConfigurations.Sale;
using DGS.Core.DomainConfigurations.Setting;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GameStore.Data
{
    public class DGSContext : DbContext
    {
        public DGSContext(DbContextOptions<DGSContext> options)
          : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dgs");
            base.OnModelCreating(modelBuilder);
            modelBuilder.Model.AddEntityType(typeof(Conversation));
            modelBuilder.Model.AddEntityType(typeof(Company));
            modelBuilder.Model.AddEntityType(typeof(CurrencyExchange));
            modelBuilder.Model.AddEntityType(typeof(Document));
            modelBuilder.Model.AddEntityType(typeof(SupportHub));
            modelBuilder.Model.AddEntityType(typeof(YoutubeLink));
            modelBuilder.Model.AddEntityType(typeof(PaymentToken));
        }
        private static void LoadConfigs(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ConversationConfiguration());
            modelBuilder.ApplyConfiguration(new ConversationDetailConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryTagConfiguration());
            modelBuilder.ApplyConfiguration(new PriceDiscountConfiguration());
            modelBuilder.ApplyConfiguration(new ProductConfiguration());
            modelBuilder.ApplyConfiguration(new ProductTagConfiguration());
            modelBuilder.ApplyConfiguration(new TagConfiguration());
            modelBuilder.ApplyConfiguration(new CommentConfiguration());
            modelBuilder.ApplyConfiguration(new CouponConfiguration());
            modelBuilder.ApplyConfiguration(new CouponItemsConfiguration());
            modelBuilder.ApplyConfiguration(new CurrencyExchangeConfiguration());
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentConfiguration());
            modelBuilder.ApplyConfiguration(new ProfitRangeConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyConfiguration());
            modelBuilder.ApplyConfiguration(new DocumentConfiguration());
            modelBuilder.ApplyConfiguration(new PermissionConfiguration());
            modelBuilder.ApplyConfiguration(new RolesConfiguration());
            modelBuilder.ApplyConfiguration(new RoleSectionsConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new ProductKeyConfiguration());
            modelBuilder.ApplyConfiguration(new ProductUserConfiguration());
            modelBuilder.ApplyConfiguration(new ProductCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductUserHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationConfiguration());
            modelBuilder.ApplyConfiguration(new CouponOrderItemConfiguration());
            modelBuilder.ApplyConfiguration(new ProductUserPriceHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new UserAddressConfiguration());
            modelBuilder.ApplyConfiguration(new CountryConfiguration());
            modelBuilder.ApplyConfiguration(new OrderItemRefundConfiguration());
            modelBuilder.ApplyConfiguration(new WithdrawalHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new WithdrawalConfiguration());
            modelBuilder.ApplyConfiguration(new WithdrawalCostConfiguration());
            modelBuilder.ApplyConfiguration(new WithdrawalPaymentTypesConfiguration());
            modelBuilder.ApplyConfiguration(new SupportHubConfiguration());
            modelBuilder.ApplyConfiguration(new ContactsUsConfiguration());
            modelBuilder.ApplyConfiguration(new ReplyContactConfiguration());
            modelBuilder.ApplyConfiguration(new UserContactConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentMethodConfiguration());
            modelBuilder.ApplyConfiguration(new WalletUserAccountConfiguration());
            modelBuilder.ApplyConfiguration(new WalletProgressHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new WalletProgressConfiguration());
            modelBuilder.ApplyConfiguration(new WalletCountryConfiguration());
            modelBuilder.ApplyConfiguration(new WalletConfiguration());
            modelBuilder.ApplyConfiguration(new WalletAssignConfiguration());
            modelBuilder.ApplyConfiguration(new WalletCodesConfiguration());
            modelBuilder.ApplyConfiguration(new UserEmailConfirmCodeConfiguration());
            modelBuilder.ApplyConfiguration(new BlogTagsConfiguration());
            modelBuilder.ApplyConfiguration(new BlogRelatedProductsConfiguration());
            modelBuilder.ApplyConfiguration(new BlogConfiguration());
            modelBuilder.ApplyConfiguration(new YoutubeLinkConfiguration());
            modelBuilder.ApplyConfiguration(new TagsConfiguration());
            modelBuilder.ApplyConfiguration(new NewsConfiguration());
            modelBuilder.ApplyConfiguration(new ProductCountryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductUserBlackListConfiguration());
            modelBuilder.ApplyConfiguration(new UserLoginActivityConfiguration());
            modelBuilder.ApplyConfiguration(new HomeSectionCategoryConfiguration());
            modelBuilder.ApplyConfiguration(new SliderConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentTokenConfiguration());
            modelBuilder.ApplyConfiguration(new UserTokenConfiguration());
            modelBuilder.ApplyConfiguration(new ProfitRangeHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new ProductPaymentMethodConfiguration());
            modelBuilder.ApplyConfiguration(new UserBlockHistoryConfiguration());
        }
        void LoadEntities(Assembly asm, ModelBuilder modelBuilder, string nameSpace)
        {
            EntityHelper.LoadEntities(asm, modelBuilder, nameSpace);
        }
    }
}
