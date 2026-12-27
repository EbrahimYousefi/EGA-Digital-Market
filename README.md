# EGA Digital Market

A full-featured, multi-vendor, multi-language digital goods marketplace built with **ASP.NET Core 3.1 (MVC & Web API)**, **Entity Framework Core**, and **SQL Server**. Designed and developed end-to-end with a clean N-Tier architecture—covering the public storefront, customer/vendor dashboards, and the full administration panel.

> **Status:** Archived / Discontinued (Source code published for portfolio and reference purposes).

---

## Key Features

### Multi-Vendor Marketplace & Digital Keys
* Vendors can list, manage, and price their own digital products (`ProductUser`, `SellerProductUser`).
* Full audit history for product edits and price changes (`ProductUserHistory`, `ProductUserPriceHistory`).
* Automated storage and delivery of digital license keys (`ProductKey`) with country-based availability (`ProductCountry`).
* Dynamic category management with tree-view support (`jsTree`) and blacklist controls.

### Wallet, Orders, Payments & Withdrawals
* Integrated user wallet accounts with top-up codes, transaction tracking, and confirmation workflows.
* Complete order lifecycle management including item-level logs, coupons/discounts, and refund workflows.
* **Multi-currency exchange**, configurable payment methods, and profit/commission range tracking.
* Vendor **withdrawal system** with payout fees, history, and multiple withdrawal types.
* Built-in sales and profit analytics views (annual profit, seller profit, top products, top sellers, and top customers).

### Full-Stack Web UI (`DGS.UI`)
Built with **ASP.NET Core MVC (Razor Views)** using modular **Areas**, **ViewModels**, and **ViewComponents** (dynamic menus and notifications) across three main layers:
* **Public Storefront (`EndUser`):** Homepage, product catalog & filtering, product details, shopping cart, checkout/payment flow, favorites/wishlist, blog, support hub, and authentication (login/register).
* **Customer & Vendor Dashboards:** Order & purchase history, wallet balance & top-ups, product reviews, internal messaging, and seller payout/withdrawal requests.
* **Admin Panel (`Admin`):**
  * **Role-Based Access Control (RBAC)** with dynamic roles, section permissions, login activity logs, and block history.
  * **Two-Factor Authentication (2FA)**, email confirmation, password reset, and profile management.
  * Automated **email notification templates** for registration, 2FA, orders, refunds, withdrawals, low stock, negative reviews, and seller requests.
  * Internal **chat and messaging system** separating admin, buyer, and seller conversations.
  * Full **CMS**: Blog, News, Newsletter, Product Reviews, Dynamic Homepage Sections, Sliders, Support Hub, and Static Policy Pages (Terms, Privacy, Refund Policy).

### Multi-Language / Localization
* Built-in localization powered by `.resx` resource files (`DGS.Resource`).
* Full UI and notification translation across **4 languages**: Default (English), **Arabic (`ar`)**, **Kurdish (`ku`)**, and **Russian (`ru`)**.

---

## Architecture & Project Structure

```text
EGA-Digital-Market/
├── DGS.Core/             # Domain models (Entities), EF Core configurations, and service interfaces
├── DGS.Data/             # DbContext (DGSContext) and Entity Framework Core migrations
├── DGS.Infrastructure/   # Business logic and service implementations
├── DGS.API/              # ASP.NET Core Web API layer
├── DGS.UI/               # Full ASP.NET Core MVC web app (Storefront, Customer/Vendor Dashboards & Admin Area)
└── DGS.Resource/         # Multi-language .resx localization resources (Default, ar, ku, ru)
