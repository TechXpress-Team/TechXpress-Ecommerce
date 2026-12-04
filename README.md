# TechXpress E-Commerce Platform

منصة تجارة إلكترونية متكاملة مبنية باستخدام **ASP.NET Core MVC** و **.NET 9** وفق معمارية متعددة الطبقات (`TechXpress.Data`، `TechXpress.Services`، `TechXpress.Web`).

---

## متطلبات النظام (System Requirements)

قبل البدء بتشغيل المشروع محلياً، تأكد من توفر الأدوات التالية:
* **.NET 9 SDK** (متوافق مع أدوات Entity Framework Core 9)
* **SQL Server** (SQL Server Express / LocalDB / SQL Server Management Studio)
* **Visual Studio 2022** (أو أي محرر يدعم C# و .NET 9 مثل VS Code)
* **Git** لإدارة النسخ والفروع

---

## خطوات التثبيت (Installation Steps)

1. استنساخ المستودع من GitHub:
   ```bash
   git clone [https://github.com/TechXpress-Team/TechXpress-Ecommerce.git](https://github.com/TechXpress-Team/TechXpress-Ecommerce.git)
   cd TechXpress-Ecommerce
---

## استراتيجية الفروع وهيكل العمل (Branching Strategy)

يعتمد المستودع على تنظيم واضح للفروع لضمان استقرار الكود وسهولة المراجعة:

* **`main`:** الفرع الرئيسي المخصص للإصدارات المستقرة والجاهزة للتسليم أو النشر.
* **`dev`:** فرع التطوير الأساسي لتجميع الميزات الجديدة والتحديثات واختبارها قبل دمجها في `main` عبر **Pull Request**.
