# Інструкції для налаштування бази даних

## Крок 1: Встановіть Entity Framework Tools (якщо ще не встановлено)

```bash
dotnet tool install --global dotnet-ef
```

Або оновіть:
```bash
dotnet tool update --global dotnet-ef
```

## Крок 2: Створіть міграцію

Перейдіть до папки DataAccess:
```bash
cd c:\Users\111\Desktop\GridEmpires\becend\DataAccess
```

Створіть міграцію:
```bash
dotnet ef migrations add InitialCreate --startup-project ..\GridEmpires_Becend\GridEmpires_Becend.csproj
```

## Крок 3: Застосуйте міграцію до бази даних

```bash
dotnet ef database update --startup-project ..\GridEmpires_Becend\GridEmpires_Becend.csproj
```

## Альтернатива: Використання Package Manager Console в Visual Studio

1. Відкрийте Package Manager Console (Tools > NuGet Package Manager > Package Manager Console)
2. Виберіть `DataAccess` як Default project
3. Виконайте:

```powershell
Add-Migration InitialCreate
Update-Database
```

## Перевірка

Після виконання команд у вас буде створено базу даних **GridEmpiresDb** з таблицями:
- Users
- Towns
- Cells
- Buildings

## Типові помилки

### Помилка: "Unable to create an object of type 'ApplicationDbContext'"
Переконайтеся, що ви вказали `--startup-project` при виконанні команд.

### Помилка: "A connection was successfully established with the server"
Перевірте Connection String у appsettings.json.

### Помилка: "The EntityFrameworkCore tools version is older"
Оновіть dotnet-ef tools:
```bash
dotnet tool update --global dotnet-ef
```
