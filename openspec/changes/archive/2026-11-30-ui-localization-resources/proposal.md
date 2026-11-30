# Все строки UI — в ресурсах

## Why

Кастомные экраны РА-Монитора (`Управление`, `Поиск`, `Файлы`, вкладки,
мобильное меню) держали русские строки прямо в разметке и коде. Из-за этого
интерфейс нельзя было перевести, при английской локали вкладки выглядели как
смесь (`Structured logs / Traces / Управление / Поиск`), а любая правка текста
требовала изменения компонентов.

## What Changes

- Добавляется ресурс `Resources/RaMonitorStrings.resx` (нейтральный,
  **английский источник**) и маркер-класс `RaMonitorStrings`.
- Русский перевод — основной и обязательный: `Resources/xlf/RaMonitorStrings.ru.xlf`
  (`state="translated"`); для остальных 13 локалей созданы xlf со
  `state="new"` — их можно переводить постепенно.
- Все пользовательские строки кастомных экранов переведены на
  `IStringLocalizer<RaMonitorStrings>`: заголовки, тулбары, aria-label/title,
  пустые состояния, ошибки, статусы, подписи кнопок.
- Названия вкладок «Управление»/«Поиск» и заголовок «Файлы» берутся из
  ресурсов (в `ResourcesLayout` и `MobileNavMenu`).
- Множественное число для счётчика панелей — ключи `One`/`Few`/`Many` с
  выбором формы по культуре (`ru`: 1 / 2–4 / 5+; остальные: 1 / other).
- Правило фиксируется в архитектуре: `AGENTS.md`, `dashboard/README.md`,
  `openspec/config.yaml` — хардкод пользовательских строк запрещён.

Вне области изменения:

- тексты chrome Aspire (используются существующие `Resources/*.resx`);
- строки панелей, приходящие из приложений (label, group, actions) — это
  данные источника, их локализует приложение;
- дефолтная культура запроса (по-прежнему из cookie/Accept-Language).

## Capabilities

### New Capabilities

- `dashboard/localization` — ресурсы, переводы и правила для строк UI.

### Modified Capabilities

Нет.

## Impact

- .NET 11: `dashboard/aspire` — `Resources/RaMonitorStrings.*`,
  `Resources/xlf/RaMonitorStrings.*.xlf`, страницы `Management`, `Search`,
  `FileBrowser`, `ResourcesLayout`, `MobileNavMenu`,
  `FileBrowserRootService`.
- .NET 10, Node.js, `docker compose` и приложения не затрагиваются.
- Документация: `AGENTS.md`, `dashboard/README.md`, `openspec/config.yaml`.
