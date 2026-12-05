# CurrencyTracker

Сервис учёта курсов валют на C# и .NET 8.

Курсы загружаются с сайта ЦБ РФ в PostgreSQL. Пользователь регистрируется и получает курсы только по валютам из своего избранного. Доступ к API идёт через API Gateway. Авторизация — JWT.

Сервисы пользователя и финансов построены по Clean Architecture. Сценарии оформлены как команды и запросы (CQRS, MediatR).

## Состав решения

| Компонент | Назначение |
| --- | --- |
| `DbMigrator` | Микросервис миграции схемы PostgreSQL |
| `CurrencyLoader` | Фоновый сервис. Читает `http://www.cbr.ru/scripts/XML_daily.asp` и заполняет таблицу `currency` |
| `User.Api` | Микросервис пользователя: регистрация, логин, логаут, обновление токенов |
| `Finance.Api` | Микросервис финансов: избранные валюты и курсы текущего пользователя |
| `ApiGateway` | API Gateway (YARP) для обоих микросервисов |
| `tests/User.UnitTests` | Unit-тесты сервиса пользователя |
| `tests/Finance.UnitTests` | Unit-тесты сервиса финансов |

Фоновый сервис unit-тестами не покрывается.

Проекты `User.*` и `Finance.*` разложены по слоям Domain, Application, Infrastructure и Api.

## Обоснование технического выбора

Одна база данных используется несколькими сервисами: мигратором, загрузчиком курсов, сервисом пользователя и сервисом финансов. Схема вынесена в общие проекты `Database.Entities` и `Database.EfCore`. Это единая точка истины по таблицам и миграциям, чтобы сервисы не расходились в описании одной и той же базы.

Запуск собран в Docker Compose: PostgreSQL, миграции и сервисы поднимаются одной командой из Visual Studio или из консоли. Swagger выведен на API Gateway, чтобы смотреть и вызывать оба API с одного адреса.

Логаут без серверного состояния ничего не отзывает: access_token остаётся действительным до истечения срока. Поэтому рядом с access_token выдаётся refresh_token. Он хранится в базе, а `POST /api/auth/logout` помечает его отозванным. Обновление пары токенов выполняется через `POST /api/auth/refresh`. Срок refresh_token одинаковый во всех конфигурациях — 7 дней. В Development срок access_token искусственно увеличен до 1 часа (в базовой конфигурации — 15 минут), чтобы при проверке сценариев не обновлять пару на каждом запросе.

Практики DDD не применялись. Сценарии задания ограничены регистрацией, сессией и чтением курсов избранных валют. Отдельных агрегатов и инвариантов, ради которых стоило бы вводить доменную модель DDD, в них нет. Общая база дополнительно усложняет такое разделение: сущностям всё равно нужен общий маппинг на одни и те же таблицы.

## База данных

PostgreSQL, база `currency`.

Таблица `currency`:

- `id` — первичный ключ
- `name` — название валюты (буквенный код ЦБ, например `USD`)
- `rate` — курс к рублю за одну единицу валюты

Таблица `user`:

- `id` — первичный ключ
- `name` — имя пользователя
- `Password` — хэш пароля

Избранные валюты пользователя хранятся в таблице `favorite`. Refresh-токены — в таблице `refresh_token`.

## Запуск

Требуются Docker Desktop, .NET 8 SDK и Visual Studio 2022. Решение: `CurrencyTracker.sln`.

### Visual Studio

Открыть решение, назначить стартовым проектом `docker-compose` и запустить (F5 или Ctrl+F5).

Поднимаются PostgreSQL, `DbMigrator`, `CurrencyLoader`, `User.Api`, `Finance.Api` и `ApiGateway`.

### Командная строка

Из корня репозитория:

```bash
docker compose up --build
```

Остановка:

```bash
docker compose down
```

Снаружи опубликован API Gateway: `http://localhost:8080`. Остальные сервисы доступны внутри сети Docker Compose.

`CurrencyLoader` при старте запрашивает курсы ЦБ и далее обновляет таблицу `currency` с интервалом 1 час. До завершения первого запроса список курсов может быть пустым.

## Swagger

http://localhost:8080/swagger

На странице два документа: User и Finance. Swagger доступен в окружении Development. `docker compose` запускает сервисы в этом окружении.

Для операций с авторизацией в Swagger указывается access_token без префикса `Bearer`.

## Авторизация

`POST /api/auth/register` и `POST /api/auth/login` возвращают пару токенов: access_token и refresh_token.

```json
{
  "token": "<access_token>",
  "refreshToken": "<refresh_token>"
}
```

- `token` — access_token. Передаётся в заголовке `Authorization: Bearer <access_token>`.
- `refreshToken` — refresh_token. Используется в `POST /api/auth/refresh` и `POST /api/auth/logout`.

Срок жизни задаётся в конфигурации JWT:

| Файл | Access token (`Lifetime`) | Refresh token (`RefreshLifetime`) |
| --- | --- | --- |
| `appsettings.json` | 15 минут | 7 дней |
| `appsettings.Development.json` | 1 час | 7 дней |

При запуске через Docker Compose действует конфигурация Development: access_token — 1 час. Срок refresh_token в обеих конфигурациях — 7 дней.

## API

Запросы выполняются через API Gateway.

| Метод | Путь | Описание |
| --- | --- | --- |
| POST | `/api/auth/register` | Регистрация. Тело: `{ "name": "...", "password": "..." }`. Ответ — пара токенов |
| POST | `/api/auth/login` | Логин. Тело то же. Ответ — пара токенов |
| POST | `/api/auth/refresh` | Обновление пары токенов. Тело: `{ "refreshToken": "..." }` |
| POST | `/api/auth/logout` | Логаут. Требуется access_token. Тело: `{ "refreshToken": "..." }` |
| POST | `/api/favorites` | Добавить валюту в избранное. Требуется access_token. Тело: `{ "name": "USD" }` |
| GET | `/api/rates` | Курсы избранных валют текущего пользователя. Требуется access_token |

Маршруты шлюза: `/api/auth` направляется в сервис пользователя, `/api/favorites` и `/api/rates` — в сервис финансов.

## Тесты

```bash
dotnet test CurrencyTracker.sln
```

Сборка решения:

```bash
dotnet build CurrencyTracker.sln
```
