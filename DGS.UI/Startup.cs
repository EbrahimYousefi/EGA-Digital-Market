using System;
using System.Globalization;
using System.Linq;
using Agrin2.Config.AutoMapper;
using Agrin2.Data;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Chat;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Communication;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Infrastructure.Services.Balance;
using DGS.Infrastructure.Services.Blogs;
using DGS.Infrastructure.Services.Chat;
using DGS.Infrastructure.Services.Commudity;
using DGS.Infrastructure.Services.Communication;
using DGS.Infrastructure.Services.Review;
using DGS.Infrastructure.Services.Sale;
using DGS.Infrastructure.Services.Setting;
using DGS.UI.Extensions;
using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.UI.Helper.SignalR.Hubs;
using DGS.UI.Helper.SignalR.Signals.Chat;
using DGS.UI.Helper.SignalR.Signals.ConversationRoom;
using DGS.UI.Helper.SignalR.Signals.Notification;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.SiteMap;
using DGS.UI.Helper.SupportHubHelper;
using DGS.UI.Helper.TranslateHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Helper.YoutubeHelper;
using DGS.UI.Services;
using DGS.UI.Services.Notifications;
using DGS.UI.Services.Payment;
using DGS.UI.ViewModels;
using GameStore.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Stripe;

namespace DGS.UI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<DGSContext>
                (options =>
                {
                    options.UseSqlServer(Configuration.GetConnectionString("DGSContextConnectionString"),
                        option =>
                        {
                            option.EnableRetryOnFailure();
                        });
                });

            services.AddTransient<DbContext>(provider =>
            {
                return provider.GetService<DGSContext>();
            });

            services.AddMvc();
            var fileSizeValue = 202428800;
            services.Configure<FormOptions>(x => x.ValueCountLimit = fileSizeValue);
            services.Configure<FormOptions>(x => x.ValueLengthLimit = fileSizeValue);

            services.AddTransient<IUnitOfWork, UnitOfWork>();

            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.AddHttpClient<IPaymentsService, PaymentsService>();

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.MinimumSameSitePolicy = SameSiteMode.Strict;
            });

            services.AddSignalR();
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);
            services.Configure<AppSettings>(Configuration);

            services.AddScoped<IUrlHelper>(x =>
            {
                var actionContext = x.GetService<IActionContextAccessor>().ActionContext;
                return new UrlHelper(actionContext);
            });

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddScoped(x =>
            {
                var actionContext = x.GetRequiredService<IActionContextAccessor>().ActionContext;
                var factory = x.GetRequiredService<IUrlHelperFactory>();
                return factory.GetUrlHelper(actionContext);
            });

            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy",
                    builder => builder
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader());
            });

            services.AddTransient<ITagService, TagService>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<ICurrencyExchangeService, CurrencyExchangeService>();
            services.AddTransient<IProfitRangeService, ProfitRangeService>();
            services.AddTransient<ICompanyService, CompanyService>();
            services.AddTransient<IPriceDiscountService, PriceDiscountService>();
            services.AddTransient<IRolesService, RolesService>();
            services.AddTransient<IRoleSectionsService, RoleSectionsService>();
            services.AddTransient<ICouponService, Infrastructure.Services.Sale.CouponService>();
            services.AddTransient<IProductService, Infrastructure.Services.Commudity.ProductService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IUserAddressService, UserAddressService>();
            services.AddTransient<IUserContactService, UserContactService>();
            services.AddTransient<IUserLoginActivityService, UserLoginActivityService>();
            services.AddTransient<ICountryService, CountryService>();
            services.AddTransient<IProductCategoryService, ProductCategoryService>();
            services.AddTransient<IPermissionService, PermissionService>();
            services.AddTransient<ICouponItemService, CouponItemService>();
            services.AddTransient<IProductUserHistoryService, ProductUserHistoryService>();
            services.AddTransient<IProductUserPriceHistoryService, ProductUserPriceHistoryService>();
            services.AddTransient<IDocumentService, DocumentService>();
            services.AddTransient<IProductTagService, ProductTagService>();
            services.AddTransient<IProductUserService, ProductUserService>();
            services.AddTransient<IProductKeyService, ProductKeyService>();
            services.AddTransient<IProductUserBlackListService, ProductUserBlackListService>();
            services.AddTransient<IOrderItemService, OrderItemService>();
            services.AddTransient<IOrderService, Infrastructure.Services.Sale.OrderService>();
            services.AddTransient<IConversationService, ConversationService>();
            services.AddTransient<IConversationDetailService, ConversationDetailService>();
            services.AddTransient<ICouponOrderItemService, CouponOrderItemService>();
            services.AddTransient<IOrderItemRefundService, OrderItemRefundService>();
            services.AddTransient<IWithdrawalHistoryService, WithdrawalHistoryService>();
            services.AddTransient<IWithdrawalService, WithdrawalService>();
            services.AddTransient<IWithdrawalCostService, WithdrawalCostService>();
            services.AddTransient<IWithdrawalPaymentTypesService, WithdrawalPaymentTypesService>();
            services.AddTransient<INotificationsService, NotificationsService>();
            services.AddTransient<INotificationService, NotificationService>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<IPaymentMethodService, Infrastructure.Services.Sale.PaymentMethodService>();
            services.AddTransient<ISupportHubService, SupportHubService>();
            services.AddTransient<IContactsUsService, ContactsUsService>();
            services.AddTransient<IReplyContactService, ReplyContactService>();
            services.AddTransient<ICommentService, CommentService>();
            services.AddTransient<IDocumentHelper, DocumentHelper>();
            services.AddTransient<ICategoryHelper, CategoryHelper>();
            services.AddTransient<IEntityHelper, EntityHelper>();
            services.AddTransient<IWorkContextHelper, WorkContextHelper>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<INotificationHub, NotificationHub>();
            services.AddTransient<IChatHub, ChatHub>();
            services.AddTransient<IUserHub, UserHub>();
            services.AddTransient<IConversationRoomHub, ConversationRoomHub>();
            services.AddTransient<ISupportHubHelper, SupportHubHelper>();
            services.AddTransient<IViewRenderServices, ViewRenderServices>();
            services.AddTransient<IService, Service>();
            services.AddTransient<IWalletUserAccountService, WalletUserAccountService>();
            services.AddTransient<IWalletService, WalletService>();
            services.AddTransient<IWalletProgressService, WalletProgressService>();
            services.AddTransient<IWalletProgressHistoryService, WalletProgressHistoryService>();
            services.AddTransient<IWalletCountryService, WalletCountryService>();
            services.AddTransient<IWalletAssignService, WalletAssignService>();
            services.AddTransient<IWalletCodesService, WalletCodesService>();
            services.AddTransient<IWithdrawalOrderItemHistoryService, WithdrawalOrderItemHistoryService>();
            services.AddTransient<IUserEmailConfirmCodeService, UserEmailConfirmCodeService>();
            services.AddTransient<IBlogTagsService, BlogTagsService>();
            services.AddTransient<IBlogService, BlogService>();
            services.AddTransient<IBlogRelatedProductsService, BlogRelatedProductsService>();
            services.AddTransient<ITagsService, TagsService>();
            services.AddTransient<IYoutubeLinkService, YoutubeLinkService>();
            services.AddTransient<INewsService, NewsService>();
            services.AddTransient<IProductCountryService, ProductCountryService>();
            services.AddTransient<IGoogleTranslate, GoogleTranslate>();
            services.AddTransient<IClientIP, ClientIP>();
            services.AddTransient<IHomeSectionCategoryService, HomeSectionCategoryService>();
            services.AddTransient<IHomeSectionService, HomeSectionService>();
            services.AddTransient<ISliderService, SliderService>();
            services.AddTransient<IYoutube, Youtube>();
            services.AddTransient<ISiteMapHelper, SiteMapHelper>();
            services.AddTransient<IPaymentTokenService, PaymentTokenService>();
            services.AddTransient<IUserTokenService, UserTokenService>();
            services.AddTransient<IProfitRangeHistoryService, ProfitRangeHistoryService>();
            services.AddTransient<IProductPaymentMethodService, ProductPaymentMethodService>();
            services.AddTransient<IUserBlockHistoryService, UserBlockHistoryService>();
            services.AddTransient<IOrderItemLogsService, OrderItemLogsService>();

            services.AddMvc(options => { options.UseHtmlEncodeModelBinding(); });

            AutoMapperConfig.Configure("DGS.UI");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            StripeConfiguration.ApiKey = "sk_test_51H1S5BEEzoo2H3Z0zgMoF2onLuBbb3BM5HZPXIcbKGpEgAD6kCG4HLcqArVo8u7ArLmuf8adcg8z8rjRGu3gYkoH000EEsVkvB";

            app.Use(async (ctx, next) =>
            {
                await next();

                if (ctx.Response.StatusCode == 404 && !ctx.Response.HasStarted)
                {
                    string originalPath = ctx.Request.Path.Value;
                    ctx.Items["originalPath"] = originalPath;
                    ctx.Request.Path = "/error/404";
                    await next();
                }
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=86400");
                    ctx.Context.Response.Headers.Append("Expires", DateTime.UtcNow.AddDays(1).ToString("R", CultureInfo.InvariantCulture));
                }
            });

            app.UseRouting();

            app.UseAuthorization();

            app.UseCors("CorsPolicy");

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<BaseHub>("/baseHub");

                endpoints.MapControllerRoute(
                     name: "admin",
                     pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "AdminDashboardRoute",
                    pattern: "{area:exists}/dashboard",
                    defaults: new { controller = "Management", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "ProductIndexRoute",
                    pattern: "category/{categoryCode}/{CategoryTitle}",
                    defaults: new { controller = "Products", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "ProductDetailsRoute",
                    pattern: "{store}/details/{productCode}/{productTitle}",
                    defaults: new { controller = "Products", action = "Details" });

                endpoints.MapControllerRoute(
                    name: "BlogDetailsRoute",
                    pattern: "blog/{blogCode}/{blogTitle}",
                    defaults: new { controller = "Blog", action = "Details" });

                endpoints.MapControllerRoute(
                    name: "CartRoute",
                    pattern: "cart",
                    defaults: new { controller = "Cart", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "CheckoutRoute",
                    pattern: "checkout",
                    defaults: new { controller = "Payment", action = "PaymentMethod" });

                endpoints.MapControllerRoute(
                    name: "FavoriteRoute",
                    pattern: "wishlist",
                    defaults: new { controller = "Favorite", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "AboutRoute",
                    pattern: "about",
                    defaults: new { controller = "About", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "ContactsRoute",
                    pattern: "contacts",
                    defaults: new { controller = "Contacts", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "NewsRoute",
                    pattern: "news",
                    defaults: new { controller = "News", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "NewsRoute",
                    pattern: "our-community",
                    defaults: new { controller = "OurCommunity", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "PrivacyAndCookiesRoute",
                    pattern: "privacy-and-Cookies",
                    defaults: new { controller = "PrivacyAndCookies", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "SupportRoute",
                    pattern: "support",
                    defaults: new { controller = "Support", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "TermsRoute",
                    pattern: "terms",
                    defaults: new { controller = "Terms", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "SupportHubsRoute",
                    pattern: "support/{supportTitle}-{supportCode}",
                    defaults: new { controller = "Support", action = "Hubs" });

                endpoints.MapControllerRoute(
                    name: "SupportHubDescriptionRoute",
                    pattern: "{supportTitle}-{supportCode}",
                    defaults: new { controller = "Support", action = "HubDescription" });

                endpoints.MapControllerRoute(
                    name: "SellerStoreRoute",
                    pattern: "store/{userName}",
                    defaults: new { controller = "Products", action = "Store" });

                endpoints.MapControllerRoute(
                    name: "BlogRoute",
                    pattern: "blogs/{tag}",
                    defaults: new { controller = "Blog", action = "Index" });

                endpoints.MapControllerRoute(
                    name: "AdminLogin",
                    pattern: "login/admin/KlDiQ9XY3ZIP8zAGCsS8ruN2uKjIaIargX",
                    defaults: new { controller = "Account", action = "AdminSignIn" });

                endpoints.MapControllerRoute(
                    name: "AccessDeniedRoute",
                    pattern: "accessdenied/{returnUri}",
                    defaults: new { controller = "Home", action = "AccessDenied" });

                endpoints.MapControllerRoute(
                    name: "ServiceUnavailableRoute",
                    pattern: "service-unavailable",
                    defaults: new { controller = "Home", action = "ServiceUnavailable" });

                endpoints.MapControllerRoute(
                    name: "ErrorRoute",
                    pattern: "error/404",
                    defaults: new { controller = "Home", action = "PageNotFound" });

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}",
                    defaults: new { controller = "Home", action = "Index" });
            });
        }
    }
}