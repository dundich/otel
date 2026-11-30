# Design: Fluent-контролы строки фильтра

## Context

`Search.razor` рисует поля выбранного фильтра из `PanelDto.Fields`: значения
живут в словарях `FilterState.Text` (string) и `FilterState.Bools` (bool),
а URL собирается из этих словарей. Контракт панели принимает дату строкой
`yyyy-MM-dd`.

## Goals / Non-Goals

**Goals**

- Визуально совпасть с `metric-groups-search` в Metrics: Fluent-поле,
  иконка поиска, высота 32 px.
- Сохранить `optgroup` в combo фильтров.
- Не менять семантику URL, Enter и сброса.

**Non-Goals**

- Замена combo на `FluentSelect` (в Fluent UI Blazor v5 нет `optgroup`).
- Свои контролы для редких типов (список, множественный выбор).
- Изменение раскладки ответов и карточек.

## Decisions

### `FluentTextInput` для текста и чисел

В v5 `FluentTextInput` заменил старый `FluentTextField` и поддерживает
`TextInputType` (`Search`, `Number`, …), `StartTemplate` и `Immediate` с
`ImmediateDelay`. Иконка поиска добавляется в `StartTemplate` только для
`TextInputType.Search`, чтобы числа не получали лупу.

### `FluentDatePicker` с `TValue="DateTime?"`

Модель хранит даты строкой `yyyy-MM-dd`, поэтому между `FilterState.Text` и
контролом стоит конвертация: `GetDate` парсит строку инвариантной культурой,
`SetDate` пишет обратно `yyyy-MM-dd`. `TValue` задаётся явно: без него
inference даёт `object` и `ValueChanged` не сходится с `DateTime?`.

### Combo остаётся нативным

`FluentSelect` в v5 — обобщённый контрол без `optgroup`; группы фильтров —
требование спеки `dashboard/search`. Поэтому `<select>` сохраняется, но
приводится к высоте 32 px и радиусу `--aspire-radius-small`.

### Enter — на контейнере строки

Обработчик `@onkeydown` перенесён с отдельных `input` на `.search-query`:
`keydown` — composed-событие и проходит из shadow DOM Fluent-контрола, а
контейнер ловит его для любого поля. Так не нужно вешать handler на каждый
компонент и не зависит от того, как Fluent splat-ит атрибуты.

### Кнопки — `FluentButton`

«Найти» — `ButtonAppearance.Primary`, «Сброс» и дополнительные действия —
`Default`. Высота 32 px и disabled-состояние дают тот же вид, что у остальных
тулбаров дашборда.

## Risks / Trade-offs

- `FluentDatePicker` показывает дату в культуре дашборда (`11/5/2026`), а в
  URL и панель уходит `2026-11-05` — визуальное отличие, но контракт стабилен.
- `Immediate` обновляет `FilterState.Text` по мере ввода (с задержкой), но URL
  по-прежнему пишется только при поиске и смене фильтра.
