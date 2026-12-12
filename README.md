# 🛒 TechXpress E-Commerce Platform

منصة تجارة إلكترونية متكاملة متخصصة في الأجهزة الإلكترونية، مبنية باستخدام **ASP.NET Core 9.0 MVC** و**Entity Framework Core 9.0** و**SQL Server** وفق معمارية متعددة الطبقات (**3-Tier Architecture**) تفصل بين طبقة البيانات، ومنطق الأعمال، وواجهة العرض لضمان سهولة التطوير والصيانة.

---

## ✨ المميزات الرئيسية (Key Features)

- **واجهة متجر متجاوبة (Responsive Storefront):** عرض الصفحة الرئيسية، الأقسام الستة (Smartphones, Laptops, Cameras, Accessories, Gaming, Smart Watches)، والمنتجات المميزة بتصميم متوافق مع الشاشات المختلفة.
- **البحث والفلترة المتقدمة:** تصفية المنتجات حسب القسم، العلامة التجارية، نطاق السعر بالعملة المحلية (EGP)، وحالة التوفر في المخزون، مع الترتيب وتقسيم الصفحات.
- **سلة تسوق ذكية (Session Cart & Promotions):** تحديث الكميات مع التحقق الفوري من المخزون المتاح في قاعدة البيانات، ودعم أكواد الخصم (`TECH10` لخصم 10% للطلبات ≥ 1,000 EGP) والخصم التلقائي (`AUTO5000` لخصم 5,000 EGP للطلبات > 50,000 EGP).
- **إتمام الشراء والدفع التجريبي (Checkout & Stripe Test Mode):** تعبئة تلقائية لبيانات التوصيل من ملف المستخدم، وتنفيذ الطلبات داخل معاملات قاعدة بيانات آمنة (Atomic Transactions) مع خصم المخزون تلقائياً وإمكانية إعادة محاولة الدفع عند الفشل دون فقدان بيانات الشحن.
- **إدارة الحسابات والطلبات والدعم:** تسجيل الدخول وإنشاء الحسابات وتحديد الأدوار (`Admin` / `Customer`) عبر **ASP.NET Core Identity**، ومتابعة مراحل تنفيذ الطلب (`Pending → Confirmed → Processing → Completed / Cancelled`)، ونماذج التواصل والتقييم.
- **لوحة تحكم المسؤول (Admin Dashboard):** إحصائيات فورية للإيرادات والطلبات والمنتجات والعملاء، وتنبيهات انخفاض المخزون (≤ 5 قطع)، وإدارة كاملة للمنتجات والأقسام والطلبات ورسائل الدعم.

---

## 🏗️ معمارية النظام وهيكل المشروع (3-Tier Architecture)

ينقسم الـ Solution إلى ثلاثة مشاريع رئيسية بالإضافة إلى مشروع الاختبارات:

- `TechXpress.Data/` — طبقة الوصول للبيانات (Entities, AppDbContext, Repositories, UnitOfWork, Migrations, DbSeeder)
- `TechXpress.Services/` — طبقة منطق الأعمال (Service Interfaces & Implementations, DTOs, Cart/Order/Payment/Admin Logic)
- `TechXpress.Web/` — طبقة العرض والتحكم (MVC Controllers, ViewModels, Razor Views, wwwroot, Program.cs)
- `TechXpress.Tests/` — اختبارات الوحدة التلقائية (MSTest Unit Tests)

---

## 🛠️ التقنيات المستخدمة (Tech Stack)

- **Backend & Framework:** ASP.NET Core 9.0 MVC (.NET 9)
- **Database & ORM:** SQL Server / LocalDB + Entity Framework Core 9.0 (Code-First)
- **Authentication & Security:** ASP.NET Core Identity (Role-Based Access Control & Anti-Forgery Tokens)
- **Payment Integration:** Stripe.net SDK v53.2.0 (Test Mode)
- **Frontend:** Razor Views, Bootstrap 5.3, jQuery 3.7, DataTables, Toastr

---

## 📋 متطلبات النظام (System Requirements)

قبل البدء بتشغيل المشروع محلياً، تأكد من توفر الأدوات التالية:

- **.NET 9 SDK** (متوافق مع أدوات Entity Framework Core 9)
- **SQL Server** (SQL Server Express أو LocalDB مع SQL Server Management Studio)
- **Visual Studio 2022** (أو أي محرر يدعم C# و .NET 9 مثل VS Code)
- **Git** لإدارة النسخ والفروع

---

## 🚀 خطوات التثبيت والتشغيل المحلي (Installation & Setup)

### 1. استنساخ المستودع من GitHub
```bash
git clone [https://github.com/TechXpress-Team/TechXpress-Ecommerce.git](https://github.com/TechXpress-Team/TechXpress-Ecommerce.git)
cd TechXpress-Ecommerce
