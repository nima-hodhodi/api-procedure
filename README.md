# SQL Proc API

یک Web API با .NET 8 که با JWT احراز هویت می‌کنه و هر Stored Procedure رو اجرا می‌کنه.

---

## ۱. راه‌اندازی SQL Server روی Docker

```bash
docker run -e "ACCEPT_EULA=Y" \
           -e "SA_PASSWORD=YourStrong@Passw0rd" \
           -p 1433:1433 \
           --name sqlserver \
           -d mcr.microsoft.com/mssql/server:2022-latest
```

## ۲. ساخت دیتابیس و Procedure

وصل شو به SQL:
```bash
docker exec -it sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U SA -P "YourStrong@Passw0rd" -No
```

اجرا کن:
```sql
CREATE DATABASE TestDB;
GO
USE TestDB;
GO

CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Department NVARCHAR(50),
    Salary DECIMAL(10,2),
    HireDate DATE
);
GO

INSERT INTO Employees (FirstName, LastName, Department, Salary, HireDate) VALUES
    (N'علی', N'احمدی', N'IT', 85000, '2021-03-15'),
    (N'سارا', N'محمدی', N'HR', 72000, '2020-07-01'),
    (N'رضا', N'کریمی', N'Finance', 91000, '2019-11-20'),
    (N'مریم', N'حسینی', N'IT', 88000, '2022-01-10'),
    (N'کامران', N'رضایی', N'Marketing', 67000, '2023-05-05');
GO

CREATE PROCEDURE sp_GetEmployees
    @Department NVARCHAR(50) = NULL,
    @MinSalary DECIMAL(10,2) = NULL
AS
BEGIN
    SELECT Id, FirstName, LastName, Department, Salary, HireDate
    FROM Employees
    WHERE (@Department IS NULL OR Department = @Department)
      AND (@MinSalary IS NULL OR Salary >= @MinSalary);
END
GO
```

## ۳. اجرای API

```bash
cd SqlProcApi
dotnet run
```

API روی `http://localhost:5000` بالا میاد.
Swagger: `http://localhost:5000/swagger`

---

## ۴. نحوه استفاده

### گرفتن Token
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin@123"}'
```

### اجرای Procedure (همه کارمندان)
```bash
curl -X POST http://localhost:5000/api/procedure/execute \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"procedureName":"sp_GetEmployees"}'
```

### فیلتر بر اساس دپارتمان
```bash
curl -X POST http://localhost:5000/api/procedure/execute \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "procedureName": "sp_GetEmployees",
    "parameters": {
      "Department": "IT",
      "MinSalary": 80000
    }
  }'
```

---

## ۵. اضافه کردن Procedure جدید

فقط دو کار باید بکنی:

**۱. Procedure رو در SQL بساز**
```sql
CREATE PROCEDURE sp_GetDepartments
AS
BEGIN
    SELECT DISTINCT Department FROM Employees;
END
```

**۲. اسمش رو به لیست سفید اضافه کن** در `Controllers/ProcedureController.cs`:
```csharp
private static readonly HashSet<string> _allowedProcedures = new(...)
{
    "sp_GetEmployees",
    "sp_GetDepartments",  // ← اینجا اضافه کن
};
```

همین! نیازی به تغییر بقیه کد نیست.

---

## ساختار پروژه

```
SqlProcApi/
├── Controllers/
│   ├── AuthController.cs      ← login و صدور token
│   └── ProcedureController.cs ← اجرای procedure ها
├── Services/
│   ├── SqlService.cs          ← اتصال به SQL و اجرای procedure
│   └── JwtService.cs          ← ساخت JWT token
├── Models/
│   └── Models.cs              ← مدل‌های درخواست/پاسخ
├── appsettings.json           ← connection string و تنظیمات JWT
└── Program.cs                 ← تنظیمات سرویس‌ها
```
