# Tasks: единый тулбар «Найти»

## 1. «Поиск»

- [x] 1.1 Обернуть `.search-query` и `.search-buttons` в `.search-form` с `margin-left: auto`.
- [x] 1.2 Убрать `flex: 1 1 auto` у `.search-query`, добавить стили `.search-form`.
- [x] 1.3 Перевести «Найти» на `ButtonAppearance.Default` и `Class="toolbar-button"`.

## 2. «Файлы»

- [x] 2.1 Убрать иконку `ArrowEnter` с кнопки «Найти», оставить текст.

## 3. Проверка

- [x] 3.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false`.
- [x] 3.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 3.3 В UI: на «Поиске» поля и кнопки справа единым блоком, «Найти» — default с текстом; поиск по Enter и кнопке работает.
- [x] 3.4 В «Файлах» кнопка «Найти» без иконки, маска применяется по Enter и кнопке.
- [x] 3.5 Узкая ширина: блок переносится целиком, без горизонтального скролла; ошибок в консоли нет.
- [x] 3.6 `docker compose config`, `dotnet build OtelDemo.slnx -c Release`, `node --check`.

## 4. Документация

- [x] 4.1 Обновить `README.md` и `dashboard/README.md`.
- [x] 4.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
