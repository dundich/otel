# Design: «Сброс» как иконка

## Context

В `Search.razor` действие сброса — `FluentButton` с текстом «Сброс».
В `FileBrowser.razor` аналогичное действие — `FluentButton` с `IconOnly`,
иконкой `Size20.Dismiss` и размером 32×32, заданным через
`fluent-button.toolbar-button[icon-only]`.

## Decisions

### Тот же рецепт, что в «Файлах»

Кнопка получает `Class="toolbar-button"`, `IconOnly="true"` и иконку
`Icons.Regular.Size20.Dismiss` с `currentColor`. Размер 32×32 задаётся в
`Search.razor.css` правилом для `fluent-button.toolbar-button[icon-only]`,
поэтому кнопка совпадает с «Очистить» в «Файлах» и не растягивает ряд.

### Текст остаётся в подсказке

`Title` и `aria-label` — «Вернуть значения фильтра»: без текста это
единственное описание действия для пользователя и скринридера. Поведение
`ResetFilter` не менялось.
