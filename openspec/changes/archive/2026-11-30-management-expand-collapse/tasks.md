# Tasks: иконки «Свернуть все» / «Развернуть все»

## 1. Тулбар и стили

- [x] 1.1 Добавить в тулбар «Управления» две кнопки с иконками `ChevronDoubleUp` / `ChevronDoubleDown`, `title` и `aria-label`.
- [x] 1.2 Добавить стили `.management-toolbar-actions` и `.management-icon-button`, выровнять кнопки по правому краю тулбара.

## 2. Поведение

- [x] 2.1 Добавить в `Management.razor.js` функцию `setAllExpanded(contentSelector, expanded)`, которая меняет `open` у всех `<details>` контента.
- [x] 2.2 Вызывать её из `SetExpandedAsync` через общий `GetJsModuleAsync`.
- [x] 2.3 Проверить, что автообновление не раскрывает свёрнутые панели и что значения/результаты не сбрасываются.

## 3. Проверка

- [x] 3.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false` на .NET 11.
- [x] 3.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 3.3 Проверить в UI на `http://localhost:18888/management`: обе кнопки видны, «Свернуть все» закрывает все секции, «Развернуть все» раскрывает, ошибок в консоли нет.
- [x] 3.4 `docker compose config`.

## 4. Документация

- [x] 4.1 Обновить `README.md` и `dashboard/README.md`.
- [x] 4.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
