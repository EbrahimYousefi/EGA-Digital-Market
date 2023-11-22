using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DGS.Data.Migrations
{
    public partial class New_Datebase : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dgs");

            migrationBuilder.CreateTable(
                name: "Category",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    ParentId = table.Column<Guid>(nullable: false),
                    Code = table.Column<int>(nullable: false),
                    categoryId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Category_Category_categoryId",
                        column: x => x.categoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Company",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    InstagramLink = table.Column<string>(nullable: true),
                    TelegramLink = table.Column<string>(nullable: true),
                    TwitterLink = table.Column<string>(nullable: true),
                    FacebookLink = table.Column<string>(nullable: true),
                    DiscordLink = table.Column<string>(nullable: true),
                    SteamLink = table.Column<string>(nullable: true),
                    YoutubeLink = table.Column<string>(nullable: true),
                    LinkedinLink = table.Column<string>(nullable: true),
                    CompanyPhone = table.Column<string>(nullable: true),
                    PrivacyCookies = table.Column<string>(nullable: true),
                    RefundPolicy = table.Column<string>(nullable: true),
                    News = table.Column<string>(nullable: true),
                    OurCommudity = table.Column<string>(nullable: true),
                    AboutUs = table.Column<string>(nullable: true),
                    TermsConditions = table.Column<string>(nullable: true),
                    PrivacyCookiesRussian = table.Column<string>(nullable: true),
                    RefundPolicyRussian = table.Column<string>(nullable: true),
                    NewsRussian = table.Column<string>(nullable: true),
                    OurCommudityRussian = table.Column<string>(nullable: true),
                    AboutUsRussian = table.Column<string>(nullable: true),
                    TermsConditionsRussian = table.Column<string>(nullable: true),
                    PrivacyCookiesArabic = table.Column<string>(nullable: true),
                    RefundPolicyArabic = table.Column<string>(nullable: true),
                    NewsArabic = table.Column<string>(nullable: true),
                    OurCommudityArabic = table.Column<string>(nullable: true),
                    AboutUsArabic = table.Column<string>(nullable: true),
                    TermsConditionsArabic = table.Column<string>(nullable: true),
                    PrivacyCookiesKurdish = table.Column<string>(nullable: true),
                    RefundPolicyKurdish = table.Column<string>(nullable: true),
                    NewsKurdish = table.Column<string>(nullable: true),
                    OurCommudityKurdish = table.Column<string>(nullable: true),
                    AboutUsKurdish = table.Column<string>(nullable: true),
                    TermsConditionsKurdish = table.Column<string>(nullable: true),
                    IsShutdown = table.Column<bool>(nullable: false),
                    PreOrderViewOrder = table.Column<int>(nullable: false),
                    SectionDesign = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Country",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    CountryCode = table.Column<string>(nullable: true),
                    Iso = table.Column<string>(nullable: true),
                    Iso3 = table.Column<string>(nullable: true),
                    NumCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Country", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CurrencyExchange",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    FromCurrency = table.Column<int>(nullable: false),
                    ToCurrency = table.Column<int>(nullable: false),
                    AmountFrom = table.Column<float>(nullable: false),
                    AmountTo = table.Column<float>(nullable: false),
                    Rate = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurrencyExchange", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Document",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    OriginName = table.Column<string>(nullable: true),
                    EntityName = table.Column<string>(nullable: true),
                    RelatedId = table.Column<Guid>(nullable: false),
                    DocumentType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Document", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeSection",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    ViewOrder = table.Column<int>(nullable: false),
                    SectionDesign = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeSection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethod",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Commission = table.Column<float>(nullable: false),
                    VerificationAmount = table.Column<float>(nullable: true),
                    NeedVerificationAmount = table.Column<bool>(nullable: false),
                    PaymentType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentToken",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Token = table.Column<string>(nullable: true),
                    IsUsed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentToken", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupportHub",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    EnglishDescription = table.Column<string>(nullable: true),
                    ArabicDescription = table.Column<string>(nullable: true),
                    KurdishDescription = table.Column<string>(nullable: true),
                    RussianDescription = table.Column<string>(nullable: true),
                    ParentId = table.Column<Guid>(nullable: false),
                    Code = table.Column<int>(nullable: false),
                    SupportHubType = table.Column<int>(nullable: true),
                    supportHubId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportHub", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupportHub_SupportHub_supportHubId",
                        column: x => x.supportHubId,
                        principalSchema: "dgs",
                        principalTable: "SupportHub",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Tag",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    Icon = table.Column<byte[]>(nullable: true),
                    TagType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tag", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tags",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserName = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    KurdishName = table.Column<string>(nullable: true),
                    EnglishName = table.Column<string>(nullable: true),
                    ArabicName = table.Column<string>(nullable: true),
                    FamilyName = table.Column<string>(nullable: true),
                    Mobile = table.Column<string>(nullable: true),
                    MobileCode = table.Column<string>(nullable: true),
                    Tell = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Nationality = table.Column<string>(nullable: true),
                    IsConfirmed = table.Column<bool>(nullable: false),
                    RequestBecomeSeller = table.Column<bool>(nullable: false),
                    UserType = table.Column<int>(nullable: false),
                    SellerType = table.Column<int>(nullable: false),
                    RequestBecomeSellerType = table.Column<int>(nullable: false),
                    RequestBecomeSellerStatus = table.Column<int>(nullable: false),
                    BirthDate = table.Column<DateTime>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    CompanyName = table.Column<string>(nullable: true),
                    RegistrationNumber = table.Column<string>(nullable: true),
                    TaxNumber = table.Column<string>(nullable: true),
                    BusinessEntityType = table.Column<int>(nullable: false),
                    MonthlyTurnover = table.Column<int>(nullable: false),
                    PayoutDestination = table.Column<string>(nullable: true),
                    CompanyRole = table.Column<int>(nullable: false),
                    IsSuspended = table.Column<bool>(nullable: false),
                    NumberOfAttempt = table.Column<int>(nullable: false),
                    IsVerified = table.Column<bool>(nullable: false),
                    TwoFactorEnabled = table.Column<bool>(nullable: false),
                    TwoFactorCode = table.Column<string>(nullable: true),
                    TwoFactorExpiryDate = table.Column<DateTime>(nullable: true),
                    VerificationStatus = table.Column<int>(nullable: false),
                    HasNews = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalPaymentTypes",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalPaymentTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "YoutubeLink",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Link = table.Column<string>(nullable: true),
                    RelatedId = table.Column<Guid>(nullable: false),
                    LinkType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YoutubeLink", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeSectionCategory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    HomeSectionId = table.Column<Guid>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeSectionCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomeSectionCategory_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_HomeSectionCategory_HomeSection_HomeSectionId",
                        column: x => x.HomeSectionId,
                        principalSchema: "dgs",
                        principalTable: "HomeSection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "RoleSections",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Url = table.Column<string>(nullable: true),
                    RolesId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleSections_Roles_RolesId",
                        column: x => x.RolesId,
                        principalSchema: "dgs",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CategoryTag",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: false),
                    TagId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryTag_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CategoryTag_Tag_TagId",
                        column: x => x.TagId,
                        principalSchema: "dgs",
                        principalTable: "Tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Blog",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    EnglishShortDescription = table.Column<string>(nullable: true),
                    ArabicShortDescription = table.Column<string>(nullable: true),
                    KurdishShortDescription = table.Column<string>(nullable: true),
                    RussianShortDescription = table.Column<string>(nullable: true),
                    EnglishDescription = table.Column<string>(nullable: true),
                    ArabicDescription = table.Column<string>(nullable: true),
                    KurdishDescription = table.Column<string>(nullable: true),
                    RussianDescription = table.Column<string>(nullable: true),
                    BlogType = table.Column<int>(nullable: false),
                    Code = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blog_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ContactsUs",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Subject = table.Column<string>(nullable: true),
                    OrderNumber = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactsUs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactsUs_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Coupon",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    FromDate = table.Column<DateTime>(nullable: false),
                    ToDate = table.Column<DateTime>(nullable: true),
                    Rate = table.Column<float>(nullable: false),
                    CouponName = table.Column<string>(nullable: true),
                    AmountOfUses = table.Column<int>(nullable: false),
                    Count = table.Column<int>(nullable: false),
                    IsSum = table.Column<bool>(nullable: false),
                    IsPercentage = table.Column<bool>(nullable: false),
                    CouponCode = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false),
                    Currency = table.Column<int>(nullable: false),
                    CouponType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupon", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Coupon_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "News",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    NewsUser = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News", x => x.Id);
                    table.ForeignKey(
                        name: "FK_News_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Notification",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    From = table.Column<Guid>(nullable: false),
                    To = table.Column<Guid>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    ReadDate = table.Column<DateTime>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    NotificationType = table.Column<int>(nullable: false),
                    EntityType = table.Column<int>(nullable: false),
                    RelatedId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notification_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Order",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    OrderNo = table.Column<int>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    IsConfirm = table.Column<bool>(nullable: false),
                    NeedToVerification = table.Column<bool>(nullable: false),
                    CommissionAmount = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Order_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    RoleId = table.Column<Guid>(nullable: false),
                    RolesId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permission_Roles_RolesId",
                        column: x => x.RolesId,
                        principalSchema: "dgs",
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Permission_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Code = table.Column<int>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    EnglishDescription = table.Column<string>(nullable: true),
                    ArabicDescription = table.Column<string>(nullable: true),
                    KurdishDescription = table.Column<string>(nullable: true),
                    RussianDescription = table.Column<string>(nullable: true),
                    SystemRequirement = table.Column<string>(nullable: true),
                    MacSystemRequirement = table.Column<string>(nullable: true),
                    LinuxSystemRequirement = table.Column<string>(nullable: true),
                    TextWarningTitle = table.Column<string>(nullable: true),
                    TextWarningMessage = table.Column<string>(nullable: true),
                    Publisher = table.Column<string>(nullable: true),
                    IsPreorder = table.Column<bool>(nullable: false),
                    IsPrivate = table.Column<bool>(nullable: false),
                    IsPublic = table.Column<bool>(nullable: false),
                    Developer = table.Column<string>(nullable: true),
                    ReleaseDate = table.Column<DateTime>(nullable: true),
                    Date = table.Column<DateTime>(nullable: true),
                    Status = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    ProductType = table.Column<int>(nullable: false),
                    WithdrawalTime = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Product_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductUserBlackList",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    SellerId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUserBlackList", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductUserBlackList_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserAddress",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    CountryId = table.Column<Guid>(nullable: false),
                    State = table.Column<string>(nullable: true),
                    City = table.Column<string>(nullable: true),
                    ZipCode = table.Column<string>(nullable: true),
                    Street = table.Column<string>(nullable: true),
                    HouseNumber = table.Column<string>(nullable: true),
                    IsDefault = table.Column<bool>(nullable: false),
                    AddressType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAddress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAddress_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "dgs",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_UserAddress_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserBlockHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    BockReason = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBlockHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserBlockHistory_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserContact",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    InstagramLink = table.Column<string>(nullable: true),
                    TelegramLink = table.Column<string>(nullable: true),
                    TwitterLink = table.Column<string>(nullable: true),
                    FacebookLink = table.Column<string>(nullable: true),
                    CompanyPhone = table.Column<string>(nullable: true),
                    CompanyName = table.Column<string>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserContact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserContact_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserEmailConfirmCode",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    IsUsed = table.Column<bool>(nullable: false),
                    ExpiryDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserEmailConfirmCode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserEmailConfirmCode_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserLoginActivity",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    EnterDate = table.Column<DateTime>(nullable: false),
                    ExitDate = table.Column<DateTime>(nullable: true),
                    Ip = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLoginActivity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserLoginActivity_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "UserToken",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Token = table.Column<string>(nullable: true),
                    IsUsed = table.Column<bool>(nullable: false),
                    ExpiryDate = table.Column<DateTime>(nullable: true),
                    UserId = table.Column<Guid>(nullable: false),
                    UserTokenType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserToken", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserToken_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Wallet",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Code = table.Column<int>(nullable: false),
                    Price = table.Column<float>(nullable: false),
                    IsApproved = table.Column<bool>(nullable: false),
                    CreatorId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wallet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wallet_User_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WalletUserAccount",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    CurrentAmount = table.Column<float>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletUserAccount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletUserAccount_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalCost",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    WithdrawalPaymentTypesId = table.Column<Guid>(nullable: false),
                    ExchangeRate = table.Column<float>(nullable: false),
                    Amount = table.Column<float>(nullable: false),
                    Currency = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalCost", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WithdrawalCost_WithdrawalPaymentTypes_WithdrawalPaymentTypesId",
                        column: x => x.WithdrawalPaymentTypesId,
                        principalSchema: "dgs",
                        principalTable: "WithdrawalPaymentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "BlogTags",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    BlogId = table.Column<Guid>(nullable: false),
                    TagsId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogTags", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlogTags_Blog_BlogId",
                        column: x => x.BlogId,
                        principalSchema: "dgs",
                        principalTable: "Blog",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BlogTags_Tags_TagsId",
                        column: x => x.TagsId,
                        principalSchema: "dgs",
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ReplyContact",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ContactsUsId = table.Column<Guid>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    ReplyDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReplyContact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReplyContact_ContactsUs_ContactsUsId",
                        column: x => x.ContactsUsId,
                        principalSchema: "dgs",
                        principalTable: "ContactsUs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Payment",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    OrderId = table.Column<Guid>(nullable: false),
                    PaymentType = table.Column<int>(nullable: false),
                    PaymentStatus = table.Column<int>(nullable: false),
                    Currency = table.Column<int>(nullable: false),
                    Total = table.Column<float>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    ConfirmDate = table.Column<DateTime>(nullable: true),
                    Ip = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payment_Order_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "dgs",
                        principalTable: "Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "BlogRelatedProducts",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: false),
                    BlogId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogRelatedProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BlogRelatedProducts_Blog_BlogId",
                        column: x => x.BlogId,
                        principalSchema: "dgs",
                        principalTable: "Blog",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_BlogRelatedProducts_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductCategory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductCategory_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProductCategory_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductCountry",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: false),
                    CountryId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCountry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductCountry_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "dgs",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProductCountry_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductPaymentMethod",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: false),
                    PaymentMethodId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPaymentMethod", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductPaymentMethod_PaymentMethod_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalSchema: "dgs",
                        principalTable: "PaymentMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProductPaymentMethod_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductTag",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: false),
                    TagId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductTag_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProductTag_Tag_TagId",
                        column: x => x.TagId,
                        principalSchema: "dgs",
                        principalTable: "Tag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProfitRange",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Rate = table.Column<float>(nullable: false),
                    IsSum = table.Column<bool>(nullable: false),
                    IsPercentage = table.Column<bool>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: true),
                    ProductId = table.Column<Guid>(nullable: true),
                    ProfitRangeType = table.Column<int>(nullable: false),
                    Currency = table.Column<int>(nullable: false),
                    FromDate = table.Column<DateTime>(nullable: true),
                    ToDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfitRange", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfitRange_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProfitRange_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Slider",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    ArabicTitle = table.Column<string>(nullable: true),
                    KurdishTitle = table.Column<string>(nullable: true),
                    RussianTitle = table.Column<string>(nullable: true),
                    ProductId = table.Column<Guid>(nullable: true),
                    Link = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Slider", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Slider_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Withdrawal",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: true),
                    ProductId = table.Column<Guid>(nullable: true),
                    WithdrawalTime = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Withdrawal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Withdrawal_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Withdrawal_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WalletCodes",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    WalletId = table.Column<Guid>(nullable: false),
                    WalletCode = table.Column<string>(nullable: true),
                    IsRedeemed = table.Column<bool>(nullable: false),
                    IsDisabled = table.Column<bool>(nullable: false),
                    WalletCodeStatus = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletCodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletCodes_Wallet_WalletId",
                        column: x => x.WalletId,
                        principalSchema: "dgs",
                        principalTable: "Wallet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WalletCountry",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    CountryId = table.Column<Guid>(nullable: false),
                    WalletId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletCountry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletCountry_Country_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "dgs",
                        principalTable: "Country",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_WalletCountry_Wallet_WalletId",
                        column: x => x.WalletId,
                        principalSchema: "dgs",
                        principalTable: "Wallet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WalletProgress",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    WalletId = table.Column<Guid>(nullable: false),
                    WalletProgressType = table.Column<int>(nullable: false),
                    ProgressType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletProgress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletProgress_Wallet_WalletId",
                        column: x => x.WalletId,
                        principalSchema: "dgs",
                        principalTable: "Wallet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductUser",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    EnglishDescription = table.Column<string>(nullable: true),
                    KurdishDescription = table.Column<string>(nullable: true),
                    ArabicDescription = table.Column<string>(nullable: true),
                    RussianDescription = table.Column<string>(nullable: true),
                    EnglishVariableItemName = table.Column<string>(nullable: true),
                    KurdishVariableItemName = table.Column<string>(nullable: true),
                    ArabicVariableItemName = table.Column<string>(nullable: true),
                    RussianVariableItemName = table.Column<string>(nullable: true),
                    VariableUnitName = table.Column<string>(nullable: true),
                    VariableItemUnit = table.Column<int>(nullable: true),
                    VariableMinimumPurchase = table.Column<int>(nullable: true),
                    VariableMaximumPurchase = table.Column<int>(nullable: true),
                    VariableProductRestrictions = table.Column<int>(nullable: true),
                    VariableAllowIntegerValues = table.Column<bool>(nullable: true),
                    IsUnlimited = table.Column<bool>(nullable: true),
                    Price = table.Column<float>(nullable: false),
                    Stock = table.Column<int>(nullable: false),
                    ProductId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Currency = table.Column<int>(nullable: false),
                    IsCanEdit = table.Column<bool>(nullable: false),
                    CurrentStatus = table.Column<int>(nullable: false),
                    InstructionsOfUse = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    DeliveryTime = table.Column<int>(nullable: true),
                    EndEditTime = table.Column<DateTime>(nullable: true),
                    IsCanCouponGenerate = table.Column<bool>(nullable: false),
                    ProfitRangeId = table.Column<Guid>(nullable: true),
                    ProductUserType = table.Column<int>(nullable: true),
                    ParametersValue = table.Column<string>(nullable: true),
                    HasParameters = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUser", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductUser_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dgs",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProductUser_ProfitRange_ProfitRangeId",
                        column: x => x.ProfitRangeId,
                        principalSchema: "dgs",
                        principalTable: "ProfitRange",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ProductUser_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProfitRangeHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProfitRangeId = table.Column<Guid>(nullable: false),
                    Rate = table.Column<float>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProfitRangeHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProfitRangeHistory_ProfitRange_ProfitRangeId",
                        column: x => x.ProfitRangeId,
                        principalSchema: "dgs",
                        principalTable: "ProfitRange",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WalletAssign",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    WalletCodesId = table.Column<Guid>(nullable: false),
                    Ip = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletAssign", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletAssign_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_WalletAssign_WalletCodes_WalletCodesId",
                        column: x => x.WalletCodesId,
                        principalSchema: "dgs",
                        principalTable: "WalletCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WalletProgressHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    WalletProgressId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    WalletProgressType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WalletProgressHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WalletProgressHistory_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_WalletProgressHistory_WalletProgress_WalletProgressId",
                        column: x => x.WalletProgressId,
                        principalSchema: "dgs",
                        principalTable: "WalletProgress",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CouponItems",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductUserId = table.Column<Guid>(nullable: true),
                    CategoryId = table.Column<Guid>(nullable: true),
                    UserId = table.Column<Guid>(nullable: true),
                    CouponId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CouponItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CouponItems_Category_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "dgs",
                        principalTable: "Category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CouponItems_Coupon_CouponId",
                        column: x => x.CouponId,
                        principalSchema: "dgs",
                        principalTable: "Coupon",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CouponItems_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CouponItems_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "PriceDiscount",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    FromDate = table.Column<DateTime>(nullable: false),
                    ToDate = table.Column<DateTime>(nullable: true),
                    Rate = table.Column<float>(nullable: false),
                    ProductUserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceDiscount", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceDiscount_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductKey",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Key = table.Column<string>(nullable: true),
                    ProductUserId = table.Column<Guid>(nullable: false),
                    IsExpired = table.Column<bool>(nullable: false),
                    ProductKeyType = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductKey", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductKey_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductUserHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    ConfirmDate = table.Column<DateTime>(nullable: true),
                    Message = table.Column<string>(nullable: true),
                    ProductUserId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUserHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductUserHistory_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ProductUserPriceHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductUserId = table.Column<Guid>(nullable: false),
                    Price = table.Column<float>(nullable: false),
                    Currency = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductUserPriceHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductUserPriceHistory_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "OrderItem",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductUserId = table.Column<Guid>(nullable: false),
                    ProductUserPriceHistoryId = table.Column<Guid>(nullable: false),
                    ProductKeyId = table.Column<Guid>(nullable: true),
                    PriceDiscountId = table.Column<Guid>(nullable: true),
                    OrderId = table.Column<Guid>(nullable: false),
                    ProfitRangeHistoryId = table.Column<Guid>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    OrderItemNo = table.Column<int>(nullable: false),
                    AmountPaid = table.Column<float>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    AdditionalPrice = table.Column<float>(nullable: false),
                    ProductUserParameters = table.Column<string>(nullable: true),
                    IsNotSatisfy = table.Column<bool>(nullable: false),
                    VariablePriceProductContent = table.Column<string>(nullable: true),
                    OrderStatus = table.Column<int>(nullable: false),
                    OrderWithdrawalStatus = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItem_Order_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "dgs",
                        principalTable: "Order",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OrderItem_PriceDiscount_PriceDiscountId",
                        column: x => x.PriceDiscountId,
                        principalSchema: "dgs",
                        principalTable: "PriceDiscount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OrderItem_ProductKey_ProductKeyId",
                        column: x => x.ProductKeyId,
                        principalSchema: "dgs",
                        principalTable: "ProductKey",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OrderItem_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OrderItem_ProductUserPriceHistory_ProductUserPriceHistoryId",
                        column: x => x.ProductUserPriceHistoryId,
                        principalSchema: "dgs",
                        principalTable: "ProductUserPriceHistory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OrderItem_ProfitRangeHistory_ProfitRangeHistoryId",
                        column: x => x.ProfitRangeHistoryId,
                        principalSchema: "dgs",
                        principalTable: "ProfitRangeHistory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Comment",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    ProductUserId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    Status = table.Column<int>(nullable: false),
                    CommentTypes = table.Column<int>(nullable: false),
                    ParentId = table.Column<Guid>(nullable: true),
                    commentId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comment_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Comment_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Comment_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Comment_Comment_commentId",
                        column: x => x.commentId,
                        principalSchema: "dgs",
                        principalTable: "Comment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "Conversation",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: true),
                    ProductUserId = table.Column<Guid>(nullable: true),
                    CreatorId = table.Column<Guid>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Code = table.Column<int>(nullable: false),
                    ConversationType = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conversation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conversation_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Conversation_ProductUser_ProductUserId",
                        column: x => x.ProductUserId,
                        principalSchema: "dgs",
                        principalTable: "ProductUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_Conversation_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "CouponOrderItem",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: false),
                    CouponItemsId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Quantity = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CouponOrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CouponOrderItem_CouponItems_CouponItemsId",
                        column: x => x.CouponItemsId,
                        principalSchema: "dgs",
                        principalTable: "CouponItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CouponOrderItem_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_CouponOrderItem_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "OrderItemLogs",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: false),
                    Logs = table.Column<string>(nullable: true),
                    OrderItemNo = table.Column<int>(nullable: false),
                    OrderDate = table.Column<DateTime>(nullable: false),
                    EnglishTitle = table.Column<string>(nullable: true),
                    Price = table.Column<float>(nullable: false),
                    WebSiteProfit = table.Column<string>(nullable: true),
                    Currency = table.Column<int>(nullable: false),
                    Quantity = table.Column<int>(nullable: false),
                    Email = table.Column<string>(nullable: true),
                    SellerEmail = table.Column<string>(nullable: true),
                    OrderStatus = table.Column<int>(nullable: false),
                    PaymentType = table.Column<int>(nullable: false),
                    RemainingPrice = table.Column<float>(nullable: false),
                    AdditionalPrice = table.Column<float>(nullable: false),
                    DiscountPriceValue = table.Column<float>(nullable: false),
                    HasCoupon = table.Column<bool>(nullable: false),
                    CouponCurrency = table.Column<int>(nullable: false),
                    IsNotSatisfy = table.Column<bool>(nullable: false),
                    CouponBySum = table.Column<bool>(nullable: false),
                    CouponCode = table.Column<string>(nullable: true),
                    CouponRateValue = table.Column<float>(nullable: false),
                    BasePrice = table.Column<float>(nullable: false),
                    PaymentMethodCommission = table.Column<float>(nullable: false),
                    CommissionAmountValue = table.Column<float>(nullable: false),
                    OrderWithdrawalStatus = table.Column<int>(nullable: false),
                    WithdrawalTime = table.Column<int>(nullable: false),
                    RemainingWithdrawalTime = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItemLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItemLogs_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "OrderItemRefund",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    PaymentMethodNumber = table.Column<string>(nullable: true),
                    RefundStatus = table.Column<int>(nullable: false),
                    RefundFee = table.Column<float>(nullable: true),
                    Currency = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItemRefund", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItemRefund_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_OrderItemRefund_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    WithdrawalNo = table.Column<int>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: true),
                    WithdrawalPaymentTypesId = table.Column<Guid>(nullable: false),
                    Amount = table.Column<float>(nullable: false),
                    WithdrawalCost = table.Column<float>(nullable: false),
                    ReceiveDebt = table.Column<float>(nullable: true),
                    TotalProfit = table.Column<float>(nullable: false),
                    TransactionId = table.Column<string>(nullable: true),
                    PaymentMethodNumber = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    WithdrawalStatus = table.Column<int>(nullable: false),
                    Currency = table.Column<int>(nullable: false),
                    Message = table.Column<string>(nullable: true),
                    Ip = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WithdrawalHistory_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_WithdrawalHistory_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_WithdrawalHistory_WithdrawalPaymentTypes_WithdrawalPaymentTypesId",
                        column: x => x.WithdrawalPaymentTypesId,
                        principalSchema: "dgs",
                        principalTable: "WithdrawalPaymentTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "ConversationDetail",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    ConversationId = table.Column<Guid>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    IsRead = table.Column<bool>(nullable: false),
                    ReadDate = table.Column<DateTime>(nullable: true),
                    MessageType = table.Column<int>(nullable: false),
                    Code = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConversationDetail", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConversationDetail_Conversation_ConversationId",
                        column: x => x.ConversationId,
                        principalSchema: "dgs",
                        principalTable: "Conversation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_ConversationDetail_User_UserId",
                        column: x => x.UserId,
                        principalSchema: "dgs",
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "WithdrawalOrderItemHistory",
                schema: "dgs",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false),
                    CreatedDate = table.Column<DateTime>(nullable: false),
                    OrderItemId = table.Column<Guid>(nullable: false),
                    WithdrawalHistoryId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WithdrawalOrderItemHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WithdrawalOrderItemHistory_OrderItem_OrderItemId",
                        column: x => x.OrderItemId,
                        principalSchema: "dgs",
                        principalTable: "OrderItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_WithdrawalOrderItemHistory_WithdrawalHistory_WithdrawalHistoryId",
                        column: x => x.WithdrawalHistoryId,
                        principalSchema: "dgs",
                        principalTable: "WithdrawalHistory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Blog_UserId",
                schema: "dgs",
                table: "Blog",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BlogRelatedProducts_BlogId",
                schema: "dgs",
                table: "BlogRelatedProducts",
                column: "BlogId");

            migrationBuilder.CreateIndex(
                name: "IX_BlogRelatedProducts_ProductId",
                schema: "dgs",
                table: "BlogRelatedProducts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_BlogTags_BlogId",
                schema: "dgs",
                table: "BlogTags",
                column: "BlogId");

            migrationBuilder.CreateIndex(
                name: "IX_BlogTags_TagsId",
                schema: "dgs",
                table: "BlogTags",
                column: "TagsId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_categoryId",
                schema: "dgs",
                table: "Category",
                column: "categoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTag_CategoryId",
                schema: "dgs",
                table: "CategoryTag",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTag_TagId",
                schema: "dgs",
                table: "CategoryTag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_OrderItemId",
                schema: "dgs",
                table: "Comment",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ProductUserId",
                schema: "dgs",
                table: "Comment",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_UserId",
                schema: "dgs",
                table: "Comment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_commentId",
                schema: "dgs",
                table: "Comment",
                column: "commentId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactsUs_UserId",
                schema: "dgs",
                table: "ContactsUs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_OrderItemId",
                schema: "dgs",
                table: "Conversation",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_ProductUserId",
                schema: "dgs",
                table: "Conversation",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Conversation_UserId",
                schema: "dgs",
                table: "Conversation",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationDetail_ConversationId",
                schema: "dgs",
                table: "ConversationDetail",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationDetail_UserId",
                schema: "dgs",
                table: "ConversationDetail",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Coupon_UserId",
                schema: "dgs",
                table: "Coupon",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponItems_CategoryId",
                schema: "dgs",
                table: "CouponItems",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponItems_CouponId",
                schema: "dgs",
                table: "CouponItems",
                column: "CouponId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponItems_ProductUserId",
                schema: "dgs",
                table: "CouponItems",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponItems_UserId",
                schema: "dgs",
                table: "CouponItems",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponOrderItem_CouponItemsId",
                schema: "dgs",
                table: "CouponOrderItem",
                column: "CouponItemsId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponOrderItem_OrderItemId",
                schema: "dgs",
                table: "CouponOrderItem",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_CouponOrderItem_UserId",
                schema: "dgs",
                table: "CouponOrderItem",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeSectionCategory_CategoryId",
                schema: "dgs",
                table: "HomeSectionCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeSectionCategory_HomeSectionId",
                schema: "dgs",
                table: "HomeSectionCategory",
                column: "HomeSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_News_UserId",
                schema: "dgs",
                table: "News",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Notification_UserId",
                schema: "dgs",
                table: "Notification",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Order_UserId",
                schema: "dgs",
                table: "Order",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_OrderId",
                schema: "dgs",
                table: "OrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_PriceDiscountId",
                schema: "dgs",
                table: "OrderItem",
                column: "PriceDiscountId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProductKeyId",
                schema: "dgs",
                table: "OrderItem",
                column: "ProductKeyId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProductUserId",
                schema: "dgs",
                table: "OrderItem",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProductUserPriceHistoryId",
                schema: "dgs",
                table: "OrderItem",
                column: "ProductUserPriceHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItem_ProfitRangeHistoryId",
                schema: "dgs",
                table: "OrderItem",
                column: "ProfitRangeHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemLogs_OrderItemId",
                schema: "dgs",
                table: "OrderItemLogs",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemRefund_OrderItemId",
                schema: "dgs",
                table: "OrderItemRefund",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemRefund_UserId",
                schema: "dgs",
                table: "OrderItemRefund",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payment_OrderId",
                schema: "dgs",
                table: "Payment",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_RolesId",
                schema: "dgs",
                table: "Permission",
                column: "RolesId");

            migrationBuilder.CreateIndex(
                name: "IX_Permission_UserId",
                schema: "dgs",
                table: "Permission",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceDiscount_ProductUserId",
                schema: "dgs",
                table: "PriceDiscount",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_UserId",
                schema: "dgs",
                table: "Product",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategory_CategoryId",
                schema: "dgs",
                table: "ProductCategory",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCategory_ProductId",
                schema: "dgs",
                table: "ProductCategory",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCountry_CountryId",
                schema: "dgs",
                table: "ProductCountry",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductCountry_ProductId",
                schema: "dgs",
                table: "ProductCountry",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductKey_ProductUserId",
                schema: "dgs",
                table: "ProductKey",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPaymentMethod_PaymentMethodId",
                schema: "dgs",
                table: "ProductPaymentMethod",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductPaymentMethod_ProductId",
                schema: "dgs",
                table: "ProductPaymentMethod",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTag_ProductId",
                schema: "dgs",
                table: "ProductTag",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTag_TagId",
                schema: "dgs",
                table: "ProductTag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUser_ProductId",
                schema: "dgs",
                table: "ProductUser",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUser_ProfitRangeId",
                schema: "dgs",
                table: "ProductUser",
                column: "ProfitRangeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUser_UserId",
                schema: "dgs",
                table: "ProductUser",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUserBlackList_UserId",
                schema: "dgs",
                table: "ProductUserBlackList",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUserHistory_ProductUserId",
                schema: "dgs",
                table: "ProductUserHistory",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductUserPriceHistory_ProductUserId",
                schema: "dgs",
                table: "ProductUserPriceHistory",
                column: "ProductUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfitRange_CategoryId",
                schema: "dgs",
                table: "ProfitRange",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfitRange_ProductId",
                schema: "dgs",
                table: "ProfitRange",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfitRangeHistory_ProfitRangeId",
                schema: "dgs",
                table: "ProfitRangeHistory",
                column: "ProfitRangeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReplyContact_ContactsUsId",
                schema: "dgs",
                table: "ReplyContact",
                column: "ContactsUsId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleSections_RolesId",
                schema: "dgs",
                table: "RoleSections",
                column: "RolesId");

            migrationBuilder.CreateIndex(
                name: "IX_Slider_ProductId",
                schema: "dgs",
                table: "Slider",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportHub_supportHubId",
                schema: "dgs",
                table: "SupportHub",
                column: "supportHubId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAddress_CountryId",
                schema: "dgs",
                table: "UserAddress",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAddress_UserId",
                schema: "dgs",
                table: "UserAddress",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserBlockHistory_UserId",
                schema: "dgs",
                table: "UserBlockHistory",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserContact_UserId",
                schema: "dgs",
                table: "UserContact",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserEmailConfirmCode_UserId",
                schema: "dgs",
                table: "UserEmailConfirmCode",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserLoginActivity_UserId",
                schema: "dgs",
                table: "UserLoginActivity",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserToken_UserId",
                schema: "dgs",
                table: "UserToken",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Wallet_CreatorId",
                schema: "dgs",
                table: "Wallet",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletAssign_UserId",
                schema: "dgs",
                table: "WalletAssign",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletAssign_WalletCodesId",
                schema: "dgs",
                table: "WalletAssign",
                column: "WalletCodesId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletCodes_WalletId",
                schema: "dgs",
                table: "WalletCodes",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletCountry_CountryId",
                schema: "dgs",
                table: "WalletCountry",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletCountry_WalletId",
                schema: "dgs",
                table: "WalletCountry",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletProgress_WalletId",
                schema: "dgs",
                table: "WalletProgress",
                column: "WalletId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletProgressHistory_UserId",
                schema: "dgs",
                table: "WalletProgressHistory",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletProgressHistory_WalletProgressId",
                schema: "dgs",
                table: "WalletProgressHistory",
                column: "WalletProgressId");

            migrationBuilder.CreateIndex(
                name: "IX_WalletUserAccount_UserId",
                schema: "dgs",
                table: "WalletUserAccount",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Withdrawal_CategoryId",
                schema: "dgs",
                table: "Withdrawal",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Withdrawal_ProductId",
                schema: "dgs",
                table: "Withdrawal",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalCost_WithdrawalPaymentTypesId",
                schema: "dgs",
                table: "WithdrawalCost",
                column: "WithdrawalPaymentTypesId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalHistory_OrderItemId",
                schema: "dgs",
                table: "WithdrawalHistory",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalHistory_UserId",
                schema: "dgs",
                table: "WithdrawalHistory",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalHistory_WithdrawalPaymentTypesId",
                schema: "dgs",
                table: "WithdrawalHistory",
                column: "WithdrawalPaymentTypesId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalOrderItemHistory_OrderItemId",
                schema: "dgs",
                table: "WithdrawalOrderItemHistory",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WithdrawalOrderItemHistory_WithdrawalHistoryId",
                schema: "dgs",
                table: "WithdrawalOrderItemHistory",
                column: "WithdrawalHistoryId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogRelatedProducts",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "BlogTags",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "CategoryTag",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Comment",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Company",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ConversationDetail",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "CouponOrderItem",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "CurrencyExchange",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Document",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "HomeSectionCategory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "News",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Notification",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "OrderItemLogs",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "OrderItemRefund",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Payment",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "PaymentToken",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Permission",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductCategory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductCountry",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductPaymentMethod",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductTag",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductUserBlackList",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductUserHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ReplyContact",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "RoleSections",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Slider",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "SupportHub",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "UserAddress",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "UserBlockHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "UserContact",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "UserEmailConfirmCode",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "UserLoginActivity",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "UserToken",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WalletAssign",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WalletCountry",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WalletProgressHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WalletUserAccount",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Withdrawal",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WithdrawalCost",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WithdrawalOrderItemHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "YoutubeLink",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Blog",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Tags",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Conversation",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "CouponItems",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "HomeSection",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "PaymentMethod",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Tag",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ContactsUs",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WalletCodes",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Country",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WalletProgress",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WithdrawalHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Coupon",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Wallet",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "OrderItem",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "WithdrawalPaymentTypes",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Order",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "PriceDiscount",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductKey",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductUserPriceHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProfitRangeHistory",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProductUser",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "ProfitRange",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Category",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "Product",
                schema: "dgs");

            migrationBuilder.DropTable(
                name: "User",
                schema: "dgs");
        }
    }
}
