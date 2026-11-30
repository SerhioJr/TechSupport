# TechSupport

Система обліку заявок на технічну підтримку. Для локального запуску використовується Docker Compose: ASP.NET Core Web API, PostgreSQL і PgAdmin.

## Вимоги

- Docker Desktop із запущеним Docker Engine;
- Docker Compose v2 (`docker compose`).

Перевірити встановлення можна командами:

```powershell
docker --version
docker compose version
```

## Запуск застосунку

Якщо локального `.env` ще немає, створіть його з шаблону та за потреби змініть демонстраційні значення:

```powershell
Copy-Item .env.example .env
```

Файл `.env` ігнорується Git. Значення з шаблону призначені лише для локальної розробки — не використовуйте їх у production.

З кореня репозиторію зберіть і запустіть усі сервіси:

```powershell
docker compose up --build -d
docker compose ps
```

Після запуску:

- Swagger UI: <http://127.0.0.1:8080/swagger>
- PgAdmin: <http://127.0.0.1:5050>

Для входу до PgAdmin використайте `PGADMIN_DEFAULT_EMAIL` і `PGADMIN_DEFAULT_PASSWORD` із `.env`. Щоб додати сервер PostgreSQL у PgAdmin, укажіть у вкладці Connection:

- Host name/address: `postgres`;
- Port: `5432`;
- Maintenance database: значення `POSTGRES_DB`;
- Username і Password: значення `POSTGRES_USER` та `POSTGRES_PASSWORD`.

PostgreSQL доступний контейнерам у внутрішній мережі Compose; його порт не відкритий на хості. API підключається до PostgreSQL за іменем сервісу `postgres`. Схема БД автоматично створюється з EF Core migrations під час старту API.

## Збереження даних і зупинка

Compose використовує іменовані volumes `postgres-data` та `pgadmin-data`, тому дані PostgreSQL і налаштування PgAdmin зберігаються після зупинки контейнерів.

Зупинити сервіси, не видаляючи дані:

```powershell
docker compose down
```

Запустити знову:

```powershell
docker compose up -d
```

> `docker compose down -v` видаляє також іменовані volumes разом із даними. Використовуйте цю команду лише якщо справді хочете повністю очистити локальну БД і конфігурацію PgAdmin.

Переглянути журнали сервісів:

```powershell
docker compose logs -f api postgres pgadmin
```
