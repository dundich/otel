# Design: ресурсы для кастомного UI

## Context

Aspire использует `Resources/*.resx` + `Resources/xlf/*.xlf` и XliffTasks.
Кастомные страницы форка были написаны с русскими литералами и без
`IStringLocalizer`. XliffTasks уже включён (`XlfSourceFormat=Resx`,
`ErrorOnOutOfDateXlf=true`), поэтому новый ресурс встраивается в существующий
процесс.

## Goals / Non-Goals

**Goals**

- Один ресурс для всех кастомных строк: `RaMonitorStrings`.
- Английский — источник, русский — обязательный перевод.
- Никаких строк в разметке; плейсхолдеры вместо конкатенации.
- Корректные формы множественного числа.

**Non-Goals**

- Переводить данные приложений (label/group/actions панелей).
- Менять дефолтную культуру запроса (cookie/Accept-Language).
- Переводить все 13 локалей сразу.

## Decisions

### Маркер-класс вместо Designer

`Resources/RaMonitorStrings.cs` — пустой `public sealed class
RaMonitorStrings` в `Aspire.Dashboard.Resources`. `IStringLocalizer<T>`
строит `ResourceManager` по полному имени типа, поэтому кодогенерация
`Designer.cs` не нужна: ключи не типизированы, зато нет ручных обновлений.

Альтернатива — Designer.cs, как у Aspire-ресурсов, — даёт compile-time ключи,
но требует регенерации и не сочетается с xlf-пайплайном без лишних шагов.

### Английский источник, русский перевод

Нейтральный resx содержит английские значения — это язык-источник для
XliffTasks. `RaMonitorStrings.ru.xlf` заполнен полностью (`state="translated"`),
остальные xlf созданы со `state="new"`: при сборке для них подставляется
английский текст, перевод можно добавить позже.

### Множественное число — три ключа и выбор по культуре

`ManagementPanelCountOne/Few/Many`. Для `ru` действуют правила 1 / 2–4 / 5+,
для остальных — 1 / other. Общий `string.Format` с `{0}` сохраняет число в
нужном месте строки.

### Вкладки и мобильное меню

`ResourcesLayout.GetTabs()` и `MobileNavMenu` получают
`IStringLocalizer<RaMonitorStrings>` и берут «Управление»/«Поиск» оттуда;
«Файлы» — `FileBrowserRootService.Title`, который отдаёт настроенный
`Dashboard:Files:Title` или ресурс `FilesTitle`.

### Строки из приложений не переводятся

`label`, `group`, `actions` — часть дескриптора панели, их формирует
приложение. Дашборд не подменяет их ресурсами: иначе сломается контракт
`GET /dashboard/panels`.
