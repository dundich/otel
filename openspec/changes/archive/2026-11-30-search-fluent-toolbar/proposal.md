# Fluent-контролы в строке фильтра «Поиска»

## Why

Строка фильтра на «Поиске» была собрана из нативных `select`/`input` с
собственными стилями: она визуально отличалась от остального дашборда, поля
были ниже остальных контролов и без иконки поиска. В Metrics такой же по смыслу
ряд — `metric-groups-search` — выглядит нативно для Aspire: Fluent-поле с
иконкой поиска и высотой 32 px.

## What Changes

- Текстовые поля строки фильтра заменяются на `FluentTextInput` с иконкой
  поиска (`TextInputType.Search`), `Immediate` и задержкой ввода.
- Числовые поля используют `FluentTextInput` с `TextInputType.Number`.
- Поля дат заменяются на `FluentDatePicker` (значение конвертируется в
  `yyyy-MM-dd` для контракта панели и URL).
- Чекбоксы — `FluentCheckbox`; read-only поля — отключённый `FluentTextInput`.
- Кнопки строки — `FluentButton`: «Найти» с `ButtonAppearance.Primary`,
  «Сброс» и дополнительные действия с `Default`.
- Combo «Фильтр» остаётся нативным `select`, чтобы сохранить `optgroup` по
  группам; его высота приводится к 32 px.
- Поведение не меняется: Enter запускает поиск, URL обновляется только при
  смене фильтра, сбросе и запуске поиска.

Вне области изменения:

- набор фильтров, дескриптор поисковой панели и контракты API;
- состояние формы в URL и сортировка групп;
- страница «Управление».

## Capabilities

### New Capabilities

Нет.

### Modified Capabilities

- `dashboard/search` — Fluent-контролы и иконка поиска в строке фильтра.

## Impact

- .NET 11: `dashboard/aspire` — `Search.razor`, `Search.razor.cs`,
  `Search.razor.css`.
- .NET 10, Node.js, `docker compose` и приложения не затрагиваются.
- Документация: `README.md`, `dashboard/README.md`.
