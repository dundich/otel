# Tasks: Fluent-контролы в строке фильтра «Поиска»

## 1. Разметка

- [x] 1.1 Заменить нативные `input` на `FluentTextInput` (текст/число), `FluentDatePicker` (дата), `FluentCheckbox` (bool) и отключённый `FluentTextInput` (readonly).
- [x] 1.2 Добавить иконку `Search` в `StartTemplate` текстовых полей, `Immediate` и `ImmediateDelay`.
- [x] 1.3 Заменить кнопки строки на `FluentButton`: «Найти» primary, остальные default.
- [x] 1.4 Перенести `@onkeydown` на контейнер `.search-query`, чтобы Enter работал для любого Fluent-поля.

## 2. Состояние и стили

- [x] 2.1 Добавить `GetText`/`SetText`, `GetDate`/`SetDate` и `GetTextInputType`; даты конвертировать в `yyyy-MM-dd`.
- [x] 2.2 Привести поля к ширине 200 px, combo — к высоте 32 px и радиусу `--aspire-radius-small`; удалить стили нативных полей и primary-кнопки.
- [x] 2.3 Убедиться, что combo остаётся нативным `select` с `optgroup`.

## 3. Проверка

- [x] 3.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false` на .NET 11.
- [x] 3.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 3.3 Проверить в UI: иконка поиска, даты через календарь, Enter запускает поиск, «Найти» использует введённое значение, «Сброс» очищает, URL обновляется только при поиске; узкий экран без переполнения; ошибок в консоли нет.
- [x] 3.4 `docker compose config`, `dotnet build OtelDemo.slnx -c Release`, `node --check src/OtlpJsTest/server.js`.

## 4. Документация

- [x] 4.1 Обновить `README.md` и `dashboard/README.md`.
- [x] 4.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
