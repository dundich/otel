# Tasks: группировка панелей

## 1. SDK панелей

- [x] 1.1 Добавить `Group` в `DashboardPanelRegistration`, `.Group(string)` в `DashboardPanelOf<T>` и `Group` в `[DashboardPanel]`; проверить, что пустая строка отклоняется.
- [x] 1.2 Добавить `Group` в `DashboardPanelDescriptor` и вычисление значения по умолчанию (`Управление` / `Найти`) в `DashboardPanelRegistry`; проверить сборку `OtelDemo.slnx`.
- [x] 1.3 Обновить XML-документацию билдера и атрибутов; проверить, что `dotnet build` не выдаёт предупреждений о документации.

## 2. Страница «Управление»

- [x] 2.1 Добавить `Group` в `PanelDto` и fallback-метод для старых дескрипторов.
- [x] 2.2 Сгруппировать `VisibleStates` по группе с сортировкой по минимальному `order`, отрисовать секции `<details open>` с заголовком и счётчиком панелей; проверить, что фильтр по приложению скрывает пустые группы.
- [x] 2.3 Добавить стили секций групп в `Management.razor.css`, сохранив текущие стили панелей; проверить вёрстку на `http://localhost:18888/management`.

## 3. Страница «Поиск»

- [x] 3.1 Сортировать `_filters` по группе, `order`, источнику и заголовку и отрисовать `<optgroup>`; проверить, что выбранный фильтр сохраняется в URL.
- [x] 3.2 Проверить группу по умолчанию «Найти» для поисковых панелей без `group`.

## 4. Демо-приложения

- [x] 4.1 Добавить `Group = "Счётчики"` в `[DashboardPanel]` app1 и `.Group("Счётчики")` для счётчика app2.
- [x] 4.2 Добавить `.Group("База данных")` для панели миграций app2.
- [x] 4.3 Добавить `group` в дескриптор JS-панели `src/OtlpJsTest/server.js` и проверить `node --check`.
- [x] 4.4 Проверить `GET /dashboard/panels` у app1, app2 и `otlp-js-test`: у каждой панели есть непустой `group`.

## 5. Документация и проверка

- [x] 5.1 Обновить `README.md`, `dashboard/README.md` и `AGENTS.md`: описание `.Group(...)`, `[DashboardPanel(Group = ...)]` и значений по умолчанию.
- [x] 5.2 Запустить `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --change group-panels`.
- [x] 5.3 Собрать `dotnet build OtelDemo.slnx -c Release` и `dashboard/host` на .NET 11, проверить `docker compose config`.
- [x] 5.4 Пересобрать контейнеры и проверить UI: группы на «Управлении», `optgroup` на «Поиске», автообновление счётчика, отсутствие ошибок в консоли.

## Workflow follow-up

- Archive the change after verification and review.
