# Переопределение подписей из конфигурации

## Why

Названия вкладок и другие значения по умолчанию заданы ресурсами и одинаковы
для всех установок. Иногда нужно переименовать их под конкретную систему —
например, «Управление» на «Контроль» — без правки `.resx` и пересборки
переводов. При этом для многоязычной установки нужны разные значения по
культурам.

## What Changes

- Добавляется сервис `DashboardLabelService` и секция конфигурации
  `Dashboard:Labels`.
- Поддерживаются две формы:
  - скаляр — прямой текст, используется для всех культур как есть;
  - объект с ключами культур (`ru`, `en`, `Default`) — перевод для текущей
    культуры.
- Приоритет: скаляр → точная культура → язык → `Default` → ресурс.
- Переопределяются вкладки `StructuredLogs`, `Traces`, `Metrics`,
  `Management`, `Search`, `Files`, подвкладка `Panels`, группы
  `ManagementGroup` и `SearchGroup`.
- Заголовки страниц «Управление», «Поиск» и «Файлы» используют то же значение,
  что и вкладка.
- Для `Files` сохранён старый ключ `Dashboard:Files:Title` как fallback.

## Capabilities

### New Capabilities

Нет.

### Modified Capabilities

- `dashboard/localization` — источник значения: конфигурация или ресурс.

## Impact

- `dashboard/aspire`: `Localization/DashboardLabelService.cs`,
  `DashboardWebApplication` (DI), `ResourcesLayout`, `MobileNavMenu`,
  `Management`, `Search`, `FileBrowserRootService`.
- Документация: `docs/di.md`, `dashboard/README.md`.
