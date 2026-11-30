# Read-only Markdown и JSON поля панелей

## Why

Сейчас значение только для чтения (`DashboardInputType.ReadOnly`) показывается
однострочным `input`. Длинный Markdown-отчёт или объект состояния в нём
нечитаемы: нет форматирования, таблиц и переносов. При этом viewer'ы Markdown и
JSON в дашборде уже есть — их использует результат действия, уведомления и
файловый браузер.

## What Changes

- В `DashboardInputType` добавляются `Markdown` и `Json`.
- В билдер добавляются `Markdown(p => p.Text, "…")` и
  `Json(p => p.Value, "…")`; в атрибутной регистрации — те же типы у
  `[DashboardInput]`.
- Поля `markdown` и `json` — display-only: свойству достаточно геттера,
  значение не отправляется обратно при действии.
- JSON-объект сериализуется в отформатированный JSON; строка показывается
  как есть.
- На «Управлении» такие поля рендерятся `ContentViewer` в теле панели на всю
  ширину строки; на «Поиске» — над результатами, вне строки фильтра.
- Read-only viewer-поля обновляются автообновлением и не попадают в URL
  поискового фильтра и в parameters запроса.

## Capabilities

### Modified Capabilities

- `dashboard/panels` — новые display-only типы полей и builder/attribute API.
- `dashboard/management` — рендер viewer-полей в теле панели.
- `dashboard/search` — рендер viewer-полей вне строки фильтра.

## Impact

- .NET 10: `dashboard/panels`, `src/App1.Api`, `src/App2.Counter`.
- .NET 11: `dashboard/aspire` (`Management`, `Search`, `PanelFieldView`).
- Node.js не затрагивается.
- Документация: `README.md`, `dashboard/README.md`, `docs/di.md`.
- Вне области: статические элементы `Markdown`/`Json` (как `Label`/`Warn`),
  переключатель вида панели, новые viewer'ы.
