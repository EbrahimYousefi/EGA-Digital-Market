# EGA Digital Market

A full-featured, multi-vendor, multi-language digital goods marketplace built with **ASP.NET Core 3.1**, **Entity Framework Core**, and **SQL Server**. Designed and developed end-to-end with a clean N-Tier architecture to handle digital key sales, vendor payouts, wallet systems, multi-currency pricing, and role-based access control.

> **Status:** Archived / Discontinued (Source code published for portfolio and reference purposes).

---

## Key Features

### Multi-Vendor Marketplace
* Vendors can list, manage, and price their own digital products (`ProductUser`, `SellerProductUser`).
* Full audit history for product edits and price changes (`ProductUserHistory`, `ProductUserPriceHistory`).
* Blacklist controls for restricted products or vendors (`ProductUserBlackList`).

### Digital Goods & License Key Management
* Structured catalog with categories, tags, and configurable price discounts (`Category`, `Tag`, `PriceDiscount`).
* Automated storage and delivery of digital license keys (`ProductKey`).
* Country-based availability and regional restrictions (`ProductCountry`).

### Wallet & Balance System
* Integrated user wallet accounts (`Wallet`, `WalletUserAccount`).
* Wallet top-up codes, assignments, and regional wallet support (`WalletCodes`, `WalletAssign`, `WalletCountry`).
* Full transaction progress tracking and history (`WalletProgress`, `WalletProgressHistory`).

### Orders, Payments & Vendor Withdrawals
* Complete order lifecycle management including item-level logs and refunds (`Order`, `OrderItem`, `OrderItemLogs`, `OrderItemRefund`).
* Coupon and promotional discount engine (`Coupon`, `CouponItems`, `CouponOrderItem`).
* Support for multiple payment methods and payment tokens (`Payment`, `PaymentMethod`, `PaymentToken`).
* **Multi-currency exchange** support (`CurrencyExchange`).
* Configurable commission and profit range tracking (`ProfitRange`, `ProfitRangeHistory`).
* Vendor **withdrawal system** with payout fees, history, and multiple withdrawal methods (`Withdrawal`, `WithdrawalCost`, `WithdrawalHistory`, `WithdrawalPaymentType`).

### Multi-Language / Localization
* Built-in localization powered by `.resx` resource files (`DGS.Resource`).
* Full UI and notification translation across **4 languages**: Default (English), **Arabic (`ar`)**, **Kurdish (`ku`)**, and **Russian (`ru`)**.

### Security & Role-Based Access Control (RBAC)
* Dynamic roles, section-level permissions, and granular access control (`Roles`, `RoleSections`, `Permission`).
* User account lifecycle with email confirmation codes, login activity logs, block history, and token management (`User`, `UserEmailConfirmCode`, `UserLoginActivity`, `UserBlockHistory`, `UserToken`).

### Communication, CMS & Support
* Internal messaging/chat system (`Conversation`, `ConversationDetail`).
* User notifications and contact/support ticket workflows (`Notification`, `ContactsUs`, `ReplyContact`, `SupportHub`).
* Built-in Blog, News, Tags, and related products linking (`Blog`, `News`, `Tags`, `BlogRelatedProducts`).
* Product reviews/comments and dynamic homepage configuration (`Comment`, `HomeSection`, `Slider`, `YoutubeLink`).

---

## Architecture & Project Structure

The solution follows a layered **N-Tier architecture** for separation of concerns and maintainability:

```text
EGA-Digital-Market/
├── DGS.Core/             # Domain models (Entities), EF Core configurations, and service interfaces
├── DGS.Data/             # DbContext (DGSContext) and Entity Framework Core migrations
├── DGS.Infrastructure/   # Business logic and service implementations
├── DGS.API/              # ASP.NET Core Web API layer (Controllers, Startup, Program)
└── DGS.Resource/         # Multi-language .resx localization resources (Default, ar, ku, ru)
