# Shop DDD — Clean Architecture

Навчальний проєкт до практичної роботи з теми «Чиста архітектура та Domain-Driven Design».

**Студент:** Бондаренко Олег  
**Група:** ТЦР-31

## Предметна область

Інтернет-магазин, у якому користувач може створити замовлення з товарами каталогу. Проєкт демонструє ізоляцію доменної логіки, bounded context та взаємодію шарів через абстракції.

## Архітектура

```text
Shop.WebApi ───────────────► Shop.Application ─────► Shop.Domain
       │                            │
       └────────────────────────────┘

Shop.Infrastructure ──────► Shop.Application
Shop.Infrastructure ──────► Shop.Domain
```

- `Shop.Domain` — сутності, value objects, інваріанти та доменні події.
- `Shop.Application` — use cases, DTO, порти та application services.
- `Shop.Infrastructure` — in-memory реалізації репозиторіїв і каталог.
- `Shop.WebApi` — HTTP API та мапінг запитів/відповідей.

## Bounded Contexts

### Product Catalog

Володіє моделлю `Product`, ціною та доступністю товару.

### Order Management

Володіє моделлю `Order`, позиціями замовлення, статусами та правилами переходів.

Контексти не використовують спільну універсальну модель. `Order` зберігає лише необхідний для замовлення snapshot даних товару: ідентифікатор, назву та ціну на момент додавання.

## Запуск

Потрібен .NET 8 SDK.

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Shop.WebApi
```

Після запуску Swagger доступний за адресою `http://localhost:5000/swagger`.

## Приклади API

```http
GET /api/products
POST /api/orders
GET /api/orders/{id}
POST /api/orders/{id}/confirm
```

Повний опис виконання наведено у [звіті](docs/report.md).
