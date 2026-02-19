<div dir="rtl">

# راهنمای استفاده از قالب Luma Solution Templates

این مستند به شما کمک می‌کند تا قالب **Luma.Solution.Templates** را در محیط **Visual Studio** یا **.NET CLI** نصب و حذف کنید.

---

## نصب قالب

1. ابتدا فایل **Luma.Solution.Templates.X.X.X.nupkg** (آخرین نسخه) را دریافت کنید.  
   - به عنوان مثال: `Luma.Solution.Templates.9.0.8.nupkg`
2. به پوشه‌ای بروید که فایل `.nupkg` در آن قرار دارد.  
3. دستور زیر را در همان مسیر اجرا کنید:

```bash
dotnet new install Luma.Solution.Templates.9.0.8.nupkg
```

پس از اجرای موفق، قالب در لیست قالب‌های `dotnet new` اضافه خواهد شد و می‌توانید از آن برای ایجاد پروژه‌های جدید استفاده کنید.

---

## حذف قالب

در صورت نیاز به حذف قالب، دستور زیر را اجرا کنید:

```bash
dotnet new uninstall Luma.Solution.Templates
```

---

## نکات مهم
- مطمئن شوید که **.NET SDK** روی سیستم شما نصب شده است.  
- همیشه از آخرین نسخه قالب استفاده کنید.  
- پس از نصب، می‌توانید با اجرای دستور زیر لیست قالب‌ها را مشاهده کنید:

```bash
dotnet new list
```

---
</div>
