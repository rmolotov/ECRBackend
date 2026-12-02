# Тесты

Соглашения по тестам бэкенда. Сейчас тесты есть только у UserManagement:
`src/Services/UserManagement/UserManagement.Tests`.

## Запуск

```bash
dotnet test ECRBackend.slnx
# или только сервис
dotnet test src/Services/UserManagement/UserManagement.Tests/UserManagement.Tests.csproj
# одна папка / один класс
dotnet test src/Services/UserManagement/UserManagement.Tests --filter "FullyQualifiedName~UserManagement.Tests.Endpoints"
dotnet test src/Services/UserManagement/UserManagement.Tests --filter "FullyQualifiedName~PlayerProfileRulesTests"
```

Docker, PostgreSQL, IdentityServer и сеть не нужны: база — SQLite in-memory, токены подписываются
тестовым ключом. Миграции к реальной БД тесты не применяют.

## Стек

| Пакет | Версия | Зачем |
|---|---|---|
| xUnit | 2.9.3 | тест-фреймворк (`[Fact]`, `[Theory]`, `IClassFixture`, `IAsyncLifetime`) |
| NSubstitute | 6.2.0 | подмена зависимостей (`IUserRepository`, `IRoleRepository`, `IUserManagementContext`, `IApplicationTransaction`, `ISender`) |
| FluentAssertions | **7.2.2** | ассерты |
| FluentValidation.TestHelper | из FluentValidation 12 | `TestValidate` / `TestValidateAsync`, `ShouldHaveValidationErrorFor` |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | `WebApplicationFactory<Program>` |
| Microsoft.EntityFrameworkCore.Sqlite | 10.0.15 | реляционная in-memory БД |

**FluentAssertions 8.x распространяется под коммерческой лицензией (Xceed).** Используется последняя
ветка 7.x под Apache 2.0 — не обновлять до 8.x без решения по лицензии.

Глобальные `using` для `Xunit`, `NSubstitute`, `FluentAssertions` объявлены в csproj.

## Именование

Тесты называются в нотации **Should When**: `Should_<ожидаемое>_When_<условие>`.

```csharp
Should_ReturnNotFound_When_UserDoesNotExist
Should_RollBackAccount_When_NickNameIsTaken
Should_ReturnForbidden_When_TokenLacksRequiredScope
```

Тело теста — Arrange / Act / Assert, разделённые пустыми строками, без комментариев-заголовков.
Класс тестов называется `<Тестируемое>Tests`; несколько маленьких классов (например, валидаторы
одной фичи) могут лежать в одном файле `<Фича>ValidatorsTests.cs`.

## Структура

Namespace совпадает с папкой (`UserManagement.Tests.<Папка>.<Фича>`), внутри папок — подпапки
по фичам: `Users`, `Roles`, `Profiles`.

| Папка | Что проверяет | Как |
|---|---|---|
| `Common/` | общие хелперы: `SqliteDatabase`, `TestData`, `TestServices` | — |
| `Commands/` | MediatR-хендлеры команд и запросов, `ValidatorBehavior`, транзакции `CreateUser` и `UpdateUserRoles` (commit / rollback) | NSubstitute для `IUserRepository` / `IRoleRepository` / `IUserManagementContext` / `IApplicationTransaction` / `ISender`; EF-хендлеры и полный конвейер `CreateUser` — на SQLite in-memory |
| `Validation/` | все FluentValidation-валидаторы (включая границы пагинации списков) и правила профиля `PlayerProfileRules` | `FluentValidation.TestHelper`; `EnsureNickNameIsFree` — на SQLite in-memory |
| `Persistence/` | EF-модель и конфигурации (`Database/`), каскад профиля от аккаунта, уникальный индекс ника, миграции; репозитории `UserRepository` и `RoleRepository` (`Repositories/`, включая постраничный `GetAll`) | SQLite in-memory; Npgsql-модель без подключения |
| `Endpoints/` | minimal API: маршруты, биндинг query/body, коды ответов, 401/403, problem details | `WebApplicationFactory<Program>` |

`PlayerProfile` в Core — анемичная сущность без поведения, поэтому отдельной папки `Domain/` нет.
Правила профиля (ник по умолчанию, нормализация, формат ника и аватара, занятость ника) живут в
`UserManagement.Application/Profiles/PlayerProfileRules.cs` и проверяются в `Validation/Profiles/PlayerProfileRulesTests.cs`.

### Роли и пользователи

- Ролевые хендлеры (`CreateRole`, `UpdateRole`, `RemoveRole`, `GetRole`, `GetRolesList`) только делегируют
  `IRoleRepository` и возвращают его результат; `GetRole` бросает `NotFoundException`, если роли нет.
  Отсутствующая роль при `Rename` / `Delete` — `NotFoundException` из репозитория (`RoleRepositoryTests`) → 404.
  `RoleRepository.FindMissing` возвращает имена (в переданном написании), для которых нет роли с таким
  нормализованным именем; проверяется на SQLite: все есть, часть нет, совпадение без учёта регистра.
- `UpdateUserRoles` (`PUT api/users/roles`): валидатор требует хотя бы один из списков `RolesToAdd` /
  `RolesToRemove`, проверяет каждое имя роли и запрещает пересечение списков без учёта регистра.
  Для каждого заданного списка с `Cascade(Stop)`: не пустой, имена уникальны без учёта регистра
  (`RolesToAdd must be unique`), все роли существуют
  (`IRoleRepository.FindMissing`, ошибка `Roles X, Y do not exist`). Правило существования асинхронное,
  поэтому валидатор вызывается только через `ValidateAsync` / `TestValidateAsync`; в тестах
  `IRoleRepository` — substitute, по умолчанию `FindMissing` возвращает пустой список, и проверяется, что
  он не вызывается, если упало более раннее правило цепочки.
  Хендлер: нет пользователя — `NotFoundException` до открытия транзакции; иначе в транзакции сначала
  добавление, потом удаление; неуспех — `Rollback` и этот результат, исключение — `Rollback` без токена
  и проброс, успех — `Commit`.
- `UpdateUser`, `UpdatePassword`, `UpdateUserRoles`: отсутствующий пользователь — `NotFoundException`
  → 404 problem (`UsersEndpointsTests`); несуществующая роль в `PUT api/users/roles` — 400 validation
  problem через настоящий конвейер (`RealPipelineEndpointsTests`).
- Удаление пользователя только по id: `RemoveUserCommand { Id }` для `DELETE api/users/{id:guid}`
  и `DELETE api/users/me`; отсутствующий пользователь — `NotFoundException` → 404.

### Хелперы

- `SqliteDatabase` — открытое соединение `DataSource=:memory:` + `EnsureCreated()`. База живёт, пока
  открыто соединение; один экземпляр — одна изолированная база (обычно на тест).
- `TestData` — сиды: `AddPlayer` создаёт и аккаунт, и профиль (у профиля FK на `AspNetUsers`),
  `Profile` собирает несохранённый профиль с нормализованным ником, фиксированное `TestData.UtcNow`.
- `TestServices` — DI как в `Program` (MediatR + валидаторы + Identity +
  `AddDbContext<IUserManagementContext, UserManagementContext>` + `UserRepository` / `RoleRepository`),
  но поверх SQLite. Для тестов репозиториев и полного конвейера (`ISender` → валидатор → хендлер → БД).

### Endpoints

`UserManagementApiFactory` запускает настоящий `Program` (поэтому в `UserManagement.Api.csproj`
есть `InternalsVisibleTo UserManagement.Tests`) и подменяет:

- `UserManagementContext` → SQLite in-memory. `Program` при старте вызывает `app.Services.ApplyMigrations()`
  (`GetPendingMigrations()` / `Migrate()`); миграции Npgsql на SQLite не выполнятся, поэтому схема создаётся из модели, а все
  миграции записываются в `__EFMigrationsHistory` как применённые;
- `ISender` → NSubstitute (кроме `RealPipelineApiFactory`, где работает настоящий конвейер);
- `JwtBearerOptions` → проверка подписи тестовым ключом, без похода за метаданными Authority.
  Токены (`TestTokens`) — настоящие JWT с `sub` и `scope`, так что маппинг `sub → NameIdentifier`,
  `CurrentUserService` и политики `ApiScopePolicy`/`UserScopePolicy` работают как в проде.

Фикстура (`IClassFixture`) общая для тестов класса; `EndpointTestBase` сбрасывает substitute
`ISender` перед каждым тестом. В `RealPipelineEndpointsTests` база общая на класс — каждый тест
создаёт своих игроков с уникальными никами.

### Пагинация

Списки (`GET api/users/all`, `GET api/roles/all`) принимают `GetUsersListQuery` / `GetRolesListQuery`
(`IPagedQuery` с не-nullable `PageNumber` / `PageSize`) и возвращают плоский
`GetPagedResponse<T>`: `pageNumber`, `pageSize`, `totalResults`, `totalPages`, `results`.
Страницу собирает Persistence (`IUserRepository.GetAll`, `IRoleRepository.GetAll`), хендлеры только
делегируют. Что где проверяется:

- `Validation/` — границы `PageNumber` 1..1000 и `PageSize` 5..1000, включая значения сразу за ними;
  запрос со значениями по умолчанию (0/0) невалиден;
- `Commands/` — хендлеры передают в репозиторий тот же экземпляр запроса и возвращают его ответ без изменений;
- `Persistence/` — `UserRepositoryTests` / `RoleRepositoryTests` на SQLite: сортировка (по имени, затем `Id`),
  Skip/Take для страницы N, неполная последняя страница, страница за концом, `TotalResults`,
  округление `TotalPages` вверх (включая пустое хранилище) и эхо запрошенных `PageNumber` / `PageSize`;
- `Endpoints/` — имена полей JSON и 400 при отсутствии `pageNumber` или `pageSize`: с `[AsParameters]`
  не-nullable `int` — обязательный query-параметр, значений по умолчанию нет.

## Ограничения SQLite

SQLite in-memory — реляционная БД (FK, уникальные индексы, CHECK, транзакции работают), но это не
PostgreSQL:

- **Маппинг `DbUpdateException` → 409** в `ApplicationExceptionHandler` срабатывает только на
  `PostgresException` (`23505`). На SQLite уникальный индекс бросает `SqliteException`, поэтому
  этот путь проверяется подставным `PostgresException` в `ExceptionHandlingTests`.
- Типы колонок другие: `Guid` и `DateTime` хранятся как `TEXT`, `varchar(n)` длину не ограничивает
  (длины проверяются по модели в `UserManagementContextModelTests`).
- Отсутствие незакоммиченных изменений модели проверяется сравнением с последним снапшотом миграций
  на Npgsql-модели без подключения к БД (`Should_HaveNoPendingModelChanges_When_ComparedWithLastSnapshot`).

## Пропущенные тесты

`[Fact(Skip = "...")]` — только для подтверждённого поведения, исправление которого спорное.
Причина пишется в `Skip`. Сейчас:

- `UserRepositoryTests.Should_ResetEmailConfirmation_When_EmailIsChanged` — `UpdateEmail`
  меняет `Email` напрямую, и `EmailConfirmed` старого адреса переносится на новый.
