# Tasks: «Сброс» как иконка

## 1. Реализация

- [x] 1.1 Перевести «Сброс» на `IconOnly` с иконкой `Size20.Dismiss`, `Title`/`aria-label` «Вернуть значения фильтра».
- [x] 1.2 Добавить размер 32×32 для `fluent-button.toolbar-button[icon-only]` в `Search.razor.css`.

## 2. Проверка

- [x] 2.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false`.
- [x] 2.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 2.3 В UI: «Сброс» — × 32×32 с подсказкой, сброс очищает поле и обновляет URL; на 950 px без переполнения; ошибок в консоли нет.
- [x] 2.4 `docker compose config`, `dotnet build OtelDemo.slnx -c Release`, `node --check`.

## 3. Документация

- [x] 3.1 Обновить `README.md` и `dashboard/README.md`.
- [x] 3.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
