# GridEmpires - Гра стратегія

## Концепція гри
- Карта з клітинками
- Місто розміром 5x5 клітинок
- Столиця в центрі (координати 2,2)
- Розвиток через будівництво та покращення будівель

## Ігрова механіка

### Ресурси
- **Їжа (Food)**: виробляється фермами
- **Робочі одиниці (Workers)**: виробляються заводами
- **Населення (Population)**: підтримується будинками

### Будівлі

1. **Столиця (Capital)**
   - Головна будівля в центрі міста (2,2)
   - Не виробляє ресурси

2. **Ферма (Farm)**
   - Виробництво: 10 їжі за рівень
   - На 15 людей потрібно 2 ферми (20 їжі)

3. **Завод (Factory)**
   - Виробництво: 10 робочих одиниць за рівень
   - Використовується для будівництва

4. **Будинок (House)**
   - Збільшує місткість населення

5. **Ринок (Market)**
   - Торгівля (для майбутніх функцій)

6. **Наукова лабораторія (Science)**
   - Дослідження (для майбутніх функцій)

## Структура проєкту

### DataAccess
- **Entities**: моделі даних (User, Town, Cell, Building)
- **Repositories**: робота з базою даних
- **Enums**: BuildingType

### GridEmpires_Becend
- **Controllers**: API endpoints
- **Program.cs**: конфігурація застосунку

## Налаштування бази даних

1. Відкрийте термінал у папці DataAccess
2. Виконайте команди:

```powershell
dotnet ef migrations add InitialCreate --startup-project ..\GridEmpires_Becend
dotnet ef database update --startup-project ..\GridEmpires_Becend
```

## Аутентифікація (JWT)

API використовує JWT токени для захисту endpoints.

### Реєстрація нового користувача

```http
POST /api/Auth/register
Content-Type: application/json

{
  "username": "player1",
  "email": "player1@example.com",
  "password": "SecurePassword123"
}
```

**Відповідь:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 1,
  "username": "player1",
  "email": "player1@example.com"
}
```

### Логін

```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "player1@example.com",
  "password": "SecurePassword123"
}
```

### Використання токена в Swagger

1. Зареєструйтесь або увійдіть через endpoints `/api/Auth/register` або `/api/Auth/login`
2. Скопіюйте отриманий `token` з відповіді
3. Натисніть кнопку **🔒 Authorize** у верхній частині Swagger UI
4. У діалоговому вікні введіть: `Bearer {ваш_токен}`
   - Наприклад: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
5. Натисніть **Authorize**, потім **Close**
6. Тепер всі запити до захищених endpoints автоматично включатимуть токен

### Використання токена в HTTP клієнті

Додайте заголовок до всіх запитів:

```http
GET /api/Towns/user/1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## API Endpoints

### Аутентифікація (без захисту)
- `POST /api/Auth/register` - реєстрація нового користувача
- `POST /api/Auth/login` - вхід в систему

### Міста (🔒 потрібна аутентифікація)
- `GET /api/towns/user/{userId}` - отримати всі міста користувача
- `GET /api/towns/{id}` - отримати місто з деталями
- `POST /api/towns` - створити нове місто
- `GET /api/towns/{id}/stats` - статистика міста

### Будівлі
- `POST /api/towns/{townId}/build` - побудувати будівлю
- `PUT /api/towns/buildings/{buildingId}/upgrade` - покращити будівлю

## Приклади запитів

### Створити місто
```json
POST /api/towns
{
  "name": "Моє перше місто",
  "userId": 1
}
```

### Побудувати ферму
```json
POST /api/towns/1/build
{
  "x": 1,
  "y": 1,
  "buildingType": 2
}
```

### Покращити будівлю
```json
PUT /api/towns/buildings/1/upgrade
```

## Запуск проєкту

```bash
cd GridEmpires_Becend
dotnet restore
dotnet run
```

Відкрийте браузер: https://localhost:7XXX/swagger
