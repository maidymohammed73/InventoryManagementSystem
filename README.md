# نظام إدارة المخزن (Inventory Management System)
**جامعة الأقصى – غزة | قسم نظم المعلومات الإدارية | مساق البرمجة المرئية**
**إشراف:** م. فداء طلال الأشقر
**إعداد الطالبين:** محمد مجدي الديراوي (1320225265)  |  عماد عماد السيد (1320222304)
**الإصدار:** ديسمبر 2026 – جاهز للعمل عبر **Visual Studio Code (VS Code)**

---

## 1. نظرة عامة على المشروع
تطبيق سطح مكتب مبني بلغة **C#** وإطار **Windows Forms** (`.NET 10.0-windows`، معمارية **`x86`**) ومتصل بقاعدة بيانات **Microsoft Access** باسم `InventoryDB.accdb`، ويدعم اللغة العربية واتجاه **RTL** بالكامل.

### بيانات تسجيل الدخول الافتراضية
- **اسم المستخدم:** `admin`
- **كلمة المرور:** `admin123` *(مشفّرة داخل جدول `Users` بخوارزمية `SHA-256 + Salt`)*

---

## 2. متطلبات التثبيت والتشغيل (مهم جداً)
> **ملاحظة:** لا يكفي تثبيت **VS Code** وحده لتشغيل مشاريع **Windows Forms**؛ يجب توفر المتطلبات التالية على نظام **Windows**:

1. **نظام التشغيل:** Windows 10 أو Windows 11.
2. **Visual Studio Code (VS Code):** مع تثبيت الإضافات الموصى بها (ستظهر رسالة تلقائية لتثبيتها عند فتح المجلد):
   - `C# Dev Kit` (`ms-dotnettools.csdevkit`)
   - `C#` (`ms-dotnettools.csharp`)
   - `.NET Install Tool` (`ms-dotnettools.vscode-dotnet-runtime`)
3. **.NET 10 SDK (مع Windows Desktop Targeting Pack & x86 Runtime):**
   - يُشترط توفر **`Microsoft.WindowsDesktop.App 10.x (x86)`** داخل `C:\Program Files (x86)\dotnet\shared\` لأن المشروع يستهدف معمارية **`x86`** للتوافق مع مشغّل Microsoft Access.
   - للتحقق من وجود الرنتايم `x86` في Terminal:
     ```powershell
     & "C:\Program Files (x86)\dotnet\dotnet.exe" --list-runtimes
     ```
4. **مشغّل Microsoft Access Database Engine (32-bit):**
   - `Microsoft.ACE.OLEDB.16.0` أو `Microsoft.ACE.OLEDB.12.0` (نسخة **32-bit / x86**).
   - يتوفر عادةً تلقائياً عند تثبيت **Microsoft Office (32-bit)**، كما يكتشفه كلاس `DatabaseHelper` تلقائياً.

---

## 3. خطوات فتح المشروع داخل VS Code
1. فك الضغط عن حزمة المشروع في مسار بسيط (يفضّل مساراً بدون رموز خاصة).
2. افتح برنامج **Visual Studio Code**.
3. من القائمة العلوية اختر: **`File` → `Open Folder...`** (أو `Ctrl + K` ثم `Ctrl + O`).
4. حدد المجلد الرئيسي للمشروع: **`InventoryManagementSystem`** (المجلد الذي يحتوي على `InventoryManagementSystem.sln` ومجلد `.vscode`).
5. عند ظهور إشعار **«This workspace has extension recommendations»** اضغط **`Install`** لتثبيت إضافات C# الموصى بها.
6. انتظر بضع ثوانٍ حتى يكتمل تحميل المشروع عبر إضافة C#.

---

## 4. تشغيل المشروع وتصحيحه باستخدام `F5`
1. تأكد من فتح المجلد الرئيسي للمشروع في VS Code (حيث يوجد مجلد `.vscode`).
2. اضغط على مفتاح **`F5`** (أو افتح قائمة **`Run and Debug`** من الشريط الجانبي).
3. الإعداد الافتراضي المُجهّز في `.vscode/launch.json` هو:
   - **`تشغيل وتصحيح نظام إدارة المخزن (Debug x86)`**
4. سيقوم VS Code تلقائياً بتنفيذ مهمة البناء `build` ثم تشغيل البرنامج بوضع التصحيح (`Debugging`) مع تحميل `InventoryDB.accdb` من نفس مجلد الإخراج.
5. كما يتوفر إعداد ثانٍ داخل القائمة لتشغيل نسخة **`Release (x86)`**.

---

## 5. البناء والتشغيل عبر VS Code Terminal
افتح الطرفية داخل VS Code بالضغط على `` Ctrl + ` `` ثم نفّذ الأوامر التالية:

- **استعادة الحزم (عند أول فتح أو نقل المشروع لجهاز آخر):**
  ```powershell
  dotnet restore InventoryManagementSystem.sln
  ```
- **بناء نسخة Debug:**
  ```powershell
  dotnet build InventoryManagementSystem.sln -c Debug
  ```
- **بناء نسخة Release:**
  ```powershell
  dotnet build InventoryManagementSystem.sln -c Release
  ```
- **تشغيل البرنامج مباشرةً من Terminal:**
  ```powershell
  dotnet run --project InventoryManagementSystem\InventoryManagementSystem.csproj
  ```

---

## 6. تشغيل نسخة `EXE` مباشرةً (دون VS Code)
للتشغيل المباشر دون فتح VS Code أو بيئة التطوير، حمّل نسخة التشغيل الجاهزة **`InventoryManagementSystem_v1.0_Win_x86.zip`** من صفحة [Releases (v1.0.0)](https://github.com/maidymohammed73/InventoryManagementSystem/releases/tag/v1.0.0)، ثم فك الضغط وشغّل **`Run_App.bat`** أو **`InventoryManagementSystem.exe`**.

> **تنبيه مهم:** حافظ على وجود ملف **`InventoryDB.accdb`** ومجلدات/ملفات `.dll` و`.json` المرافقة داخل **نفس المجلد** مع `InventoryManagementSystem.exe` عند نقله.

---

## 7. هيكل المشروع
```text
InventoryManagementSystem/
├── .vscode/                             # إعدادات VS Code (launch.json, tasks.json, settings.json, extensions.json)
├── InventoryManagementSystem.sln        # ملف الحل
├── README.md                            # هذا الدليل (شرح الفتح والتشغيل في VS Code)
├── Docs/                                # التوثيق النهائي (DOCX & PDF)
└── InventoryManagementSystem/
    ├── InventoryManagementSystem.csproj # إعدادات المشروع (net10.0-windows, WinForms, x86, OleDb)
    ├── InventoryDB.accdb                # قاعدة بيانات Access الأصلية (تُنسخ تلقائياً للإخراج)
    ├── Program.cs                       # نقطة بداية التشغيل
    ├── Data/                            # DatabaseHelper.cs, Product.cs, UserInfo.cs
    ├── Services/                        # InventoryInsightsService.cs (الإضافات الأربع)
    ├── Forms/                           # LoginForm, MainForm, AddProductForm, EditProductForm, InsightsForm
    └── UI/                              # ThemeHelper.cs, SimpleBarChart.cs
```

---

## 8. الاختصارات والمزايا السريعة
- **`Ctrl + N`**: فتح شاشة إضافة صنف جديد.
- **`F5` (داخل البرنامج)**: تحديث الجدول وبطاقات المؤشرات.
- **النقر المزدوج (`Double Click`)** على أي صف: فتح شاشة تعديل وحذف الصنف.
- **زر «التحليلات والتنبيهات»**: فتح الإضافات الأربع:
  - **محمد مجدي الديراوي:** تنبيهات المخزون المنخفض + تحليلات المخزون والرسم البياني (`GDI+`).
  - **عماد عماد السيد:** اقتراحات إعادة الطلب + تنبيهات انتهاء الصلاحية.

---

## 9. حل المشكلات الشائعة (Troubleshooting)
- **خطأ: `Failed to load hostfxr.dll (HRESULT: 0x800700C1)` داخل VS Code Terminal:**
  يحدث هذا عند ضبط `DOTNET_ROOT` على نسخة 64-bit بينما المشروع مبني بمعمارية `x86` (للتوافق مع Access 32-bit). تم حل هذه المشكلة نهائياً داخل `.vscode/settings.json` و`.vscode/launch.json` بتعيين `DOTNET_ROOT(x86)` و`DOTNET_ROOT_X86`. في حال فتحت Terminal قديماً قبل التحديث، أغلق الطرفية وافتح واحدة جديدة أو نفّذ:
  ```powershell
  $env:DOTNET_ROOT_X86 = "C:\Program Files (x86)\dotnet"
  dotnet run --project InventoryManagementSystem\InventoryManagementSystem.csproj
  ```
- **خطأ: `Microsoft.ACE.OLEDB.16.0 provider is not registered`:**
  تأكد من تثبيت **Microsoft Access Database Engine (32-bit)** وتأكد أن المشروع يُبنى بمعمارية **`x86`** (مضبوطة تلقائياً في `.csproj` و`launch.json`).
- **ملاحظة تصميم الواجهات في VS Code:**
  لا يتضمن VS Code مصمماً رسومياً سحب-وإفلات (Drag & Drop) لنماذج WinForms؛ جميع الواجهات مبنية بكود `*.Designer.cs` قياسي ومنظم يعمل بشكل كامل في التشغيل والـ Build، ويمكن تعديلها أو فتحها في Visual Studio أيضاً عند الرغبة.
- **عرض التاريخ الهجري في `DateTimePicker`:**
  يتبع عنصر التاريخ إعدادات اللغة الإقليمية في Windows (`ar-SA`)، بينما تُخزن التواريخ فعلياً في Access وتُعرض في الجداول بالتقويم الميلادي (`yyyy-MM-dd`).

