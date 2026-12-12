# 🛒 TechXpress E-Commerce Platform

منصة تجارة إلكترونية متكاملة متخصصة في الأجهزة الإلكترونية، مبنية باستخدام *ASP.NET Core 9.0 MVC* و*Entity Framework Core 9.0* و*SQL Server* وفق معمارية متعددة الطبقات (*3-Tier Architecture*) تفصل بين طبقة البيانات، ومنطق الأعمال، وواجهة العرض لضمان سهولة التطوير والصيانة.

---

## ✨ المميزات الرئيسية (Key Features)

* *واجهة متجر متجاوبة (Responsive Storefront):* عرض الصفحة الرئيسية، الأقسام الستة (Smartphones, Laptops, Cameras, Accessories, Gaming, Smart Watches)، والمنتجات المميزة بتصميم متوافق مع الشاشات المختلفة.
* *البحث والفلترة المتقدمة:* تصفية المنتجات حسب القسم، العلامة التجارية، نطاق السعر بالعملة المحلية (EGP)، وحالة التوفر في المخزون، مع الترتيب وتقسيم الصفحات.
* *سلة تسوق ذكية (Session Cart & Promotions):* تحديث الكميات مع التحقق الفوري من المخزون المتاح في قاعدة البيانات، ودعم أكواد الخصم (TECH10 لخصم 10% للطلبات ≥ 1,000 EGP) والخصم التلقائي (AUTO5000 لخصم 5,000 EGP للطلبات > 50,000 EGP).
* *إتمام الشراء والدفع التجريبي (Checkout & Stripe Test Mode):* تعبئة تلقائية لبيانات التوصيل من ملف المستخدم، وتنفيذ الطلبات داخل معاملات قاعدة بيانات آمنة (Atomic Transactions) مع خصم المخزون تلقائياً وإمكانية إعادة محاولة الدفع عند الفشل دون فقدان بيانات الشحن.
* *إدارة الحسابات والطلبات والدعم:* تسجيل الدخول وإنشاء الحسابات وتحديد الأدوار (Admin / Customer) عبر *ASP.NET Core Identity*، ومتابعة مراحل تنفيذ الطلب (Pending → Confirmed → Processing → Completed / Cancelled)، ونماذج التواصل والتقييم.
* *لوحة تحكم المسؤول (Admin Dashboard):* إحصائيات فورية للإيرادات والطلبات والمنتجات والعملاء، وتنبيهات انخفاض المخزون (≤ 5 قطع)، وإدارة كاملة للمنتجات والأقسام والطلبات ورسائل الدعم.

---

## 🏗️ معمارية النظام وهيكل المشروع (3-Tier Architecture)

ينقسم الـ Solution إلى ثلاثة مشاريع رئيسية بالإضافة إلى مشروع الاختبارات:

* TechXpress.Data/ — طبقة الوصول للبيانات (Entities, AppDbContext, Repositories, UnitOfWork, Migrations, DbSeeder)
* TechXpress.Services/ — طبقة منطق الأعمال (Service Interfaces & Implementations, DTOs, Cart/Order/Payment/Admin Logic)
* TechXpress.Web/ — طبقة العرض والتحكم (MVC Controllers, ViewModels, Razor Views, wwwroot, Program.cs)
* TechXpress.Tests/ — اختبارات الوحدة التلقائية (MSTest Unit Tests)

---

## 🛠️ التقنيات المستخدمة (Tech Stack)

* *Backend & Framework:* ASP.NET Core 9.0 MVC (.NET 9)
* *Database & ORM:* SQL Server / LocalDB + Entity Framework Core 9.0 (Code-First)
* *Authentication & Security:* ASP.NET Core Identity (Role-Based Access Control & Anti-Forgery Tokens)
* *Payment Integration:* Stripe.net SDK v53.2.0 (Test Mode)
* *Frontend:* Razor Views, Bootstrap 5.3, jQuery 3.7, DataTables, Toastr

---

## 📋 متطلبات النظام (System Requirements)

قبل البدء بتشغيل المشروع محلياً، تأكد من توفر الأدوات التالية:

* *.NET 9 SDK* (متوافق مع أدوات Entity Framework Core 9)
* *SQL Server* (SQL Server Express أو LocalDB مع SQL Server Management Studio)
* *Visual Studio 2022* (أو أي محرر يدعم C# و .NET 9 مثل VS Code)
* *Git* لإدارة النسخ والفروع

---

## 🚀 خطوات التثبيت والتشغيل المحلي (Installation & Setup)

### 1. استنساخ المستودع من GitHub
git clone https://github.com/TechXpress-Team/TechXpress-Ecommerce.git
cd TechXpress-Ecommerce

### 2. إعداد ملف الاتصال (appsettings.json)
تأكد من ضبط سلسلة الاتصال بقاعدة البيانات داخل ملف TechXpress.Web/appsettings.json (ومفاتيح Stripe الاختبارية في وضع الاختبار):

* *DefaultConnection:* "Server=(localdb)\\mssqllocaldb;Database=TechXpressDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
* *Stripe:* PublishableKey, SecretKey, WebhookSecret (مفاتيح الاختبار التجريبية pk_test_... / sk_test_...)
(ملاحظة: في حال استخدام SQL Server Express بدلاً من LocalDB، عدّل Server إلى .\\SQLEXPRESS).

### 3. تحديث قاعدة البيانات وتهيئة البيانات الأولية
يطبّق المشروع الترحيلات (Migrations) ويهيئ البيانات الأولية تلقائياً عبر DbSeeder عند التشغيل، أو يمكنك تطبيق التحديث يدوياً عبر الأمر التالي:

dotnet ef database update --project TechXpress.Data --startup-project TechXpress.Web

### 4. تشغيل التطبيق
* *من Visual Studio:* افتح ملف TechXpress.sln، عيّن TechXpress.Web كـ Startup Project، ثم اضغط F5 أو Ctrl + F5.
* *من سطر الأوامر (CLI):* dotnet run --project TechXpress.Web

---

## 🔐 الحسابات التجريبية الافتراضية (Seeded Demo Accounts)

يقوم DbSeeder بإنشاء حسابات تجريبية جاهزة لاختبار الصلاحيات والنظام:

| الدور (Role) | البريد الإلكتروني (Email) | الوصف |
| :--- | :--- | :--- |
| *Admin* | admin@techxpress.com | الوصول الكامل للوحة تحكم الإدارة (/Admin/Dashboard) وإدارة المتجر |
| *Customer* | sara@example.com | حساب عميل جاهز لتجربة السلة والدفع وتتبع الطلبات |

---

## 🧪 تشغيل الاختبارات (Running Unit Tests)

يحتوي المشروع على اختبارات وحدة تلقائية باستخدام *MSTest* داخل مشروع TechXpress.Tests، ويمكن تشغيلها عبر *Test Explorer* في Visual Studio أو باستخدام الأمر:

dotnet test

---

## 🌿 استراتيجية الفروع وهيكل العمل (Branching Strategy)

يعتمد المستودع على تنظيم واضح للفروع لضمان استقرار الكود وسهولة المراجعة:

* *main:* الفرع الرئيسي المخصص للإصدارات المستقرة والجاهزة للتسليم أو النشر.
* *dev:* فرع التطوير الأساسي لتجميع الميزات الجديدة والتحديثات واختبارها قبل دمجها في main عبر *Pull Request*.
* **فروع الميزات (feature/*):** فروع فرعية يعمل عليها أعضاء الفريق لكل جزء مستقل ثم تُدمج في dev بعد المراجعة.

---

## 👥 فريق العمل (Project Team)

* *Frontend & UI/UX:*
  * Sara Mohamed El-Husseiny — Project Overview, UI/UX & Storefront
  * Ahmed Ibrahim Abdel-Samee — Shopping Cart, Checkout, Orders & Account UI
  * Mariam Sami Mostafa — Admin Dashboard UI, Responsive Design & QA
* *Backend & Database:*
  * Rana Bakr El-Sayed — System Architecture, Data Layer & Database Schema
  * Ahmed Mohamed Tawakl — Business Services, Controllers, Payments & Security
