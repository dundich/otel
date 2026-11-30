# Design: вкладки в меню навигации

## Context

`MainLayout` на мобильном (< 768 px) рисует кнопку
`#dashboard-navigation-button` («Навигация на уровне сайта»), которая
открывает `MobileNavMenu`. Меню строится из `GetMobileNavMenuEntries()` и
раньше содержало внешние ссылки Aspire (репозиторий, горячие клавиши,
документация, агенты ИИ), уведомления и параметры.

Вкладки страниц определены в `ResourcesLayout.GetTabs()`; их URL зависят от
выбранного ресурса. Меню находится в `MainLayout`, который не видит
`ResourcesLayout`, поэтому переиспользовать `GetTabs()` напрямую нельзя.

## Goals / Non-Goals

**Goals**

- Дать на узком экране меню с теми же разделами, что и вкладки.
- Убрать из меню ссылки, не относящиеся к демо.
- Переименовать раздел журналов в русской локализации.

**Non-Goals**

- Менять десктопную строку вкладок и её overflow-меню.
- Сохранять выбранный ресурс при переходе из меню (меню открывает раздел для
  всех источников).
- Убирать ссылки на репозиторий и документацию из диалога справки.

## Decisions

### Меню строит ссылки через `DashboardUrls`

`DashboardUrls.StructuredLogsUrl()`, `TracesUrl()`, `MetricsUrl()`,
`ManagementUrl()`, `SearchUrl()`, `FilesUrl()` дают адреса разделов без
привязки к выбранному ресурсу. Это совпадает с переходом по вкладке после
«All sources» и не требует доступа к `GetTabs()` из внешнего layout.

Альтернатива — прокидывать список вкладок из `ResourcesLayout` через
каскадный параметр или сервис — даёт сохранение выбора ресурса, но требует
синхронизации состояния между layout'ами и перерисовки меню при смене
выделения. Для демо это избыточно.

### Иконки и локализация — из существующих источников

Иконки берутся из `DesktopNavMenu` (`StructuredLogsIcon`, `TracesIcon`,
`MetricsIcon`) и `Icons.*.Size24`; названия — из тех же ресурсов, что и
вкладки (`StructuredLogsHeader`, `NavMenuTracesTab`, `NavMenuMetricsTab`),
«Управление»/«Поиск» — те же строки, что в `ResourcesLayout.GetTabs()`.
«Файлы» — `FileBrowserRootService.Title`.

### Активный пункт

`LinkMatchRegex` строится существующим `GetNonIndexPageRegex(url)`: пункт
подсвечивается и на вложенных страницах (`/files/logs`).

### «Журналы» в русской локализации

Меняются `target` в `Resources/xlf/StructuredLogs.ru.xlf`
(`StructuredLogsHeader`, `StructuredLogsPageTitle`) и
`Resources/xlf/Layout.ru.xlf` (`NavMenuStructuredLogsTab`). Английские
строки остаются «Structured logs».
