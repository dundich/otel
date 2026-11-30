# Tasks: Fluent-поле маски в файловом браузере

## 1. Разметка и стили

- [x] 1.1 Заменить нативный `input.file-mask` на `FluentTextInput` с иконкой поиска в `StartTemplate`, `Immediate` и обёрткой `.file-mask-field` для Enter.
- [x] 1.2 Заменить иконку кнопки «Найти» на `ArrowEnter` и подсказку на «Найти (Enter)».
- [x] 1.3 Добавить `SetMask` в code-behind, убрать `@bind` нативного ввода.
- [x] 1.4 Удалить стили `.file-mask`, задать ширину Fluent-поля 220 px и высоту иконок тулбара 32 px.

## 2. Проверка

- [x] 2.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false` на .NET 11.
- [x] 2.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 2.3 Проверить в UI: поле с лупой высотой 32 px, Enter по `*.json` оставляет `config.json`, кнопка с иконкой Enter по `*.log` оставляет логи, «Очистить» возвращает `*` и все файлы; ошибок в консоли нет.
- [x] 2.4 `docker compose config`, `dotnet build OtelDemo.slnx -c Release`, `node --check src/OtlpJsTest/server.js`.

## 3. Документация

- [x] 3.1 Обновить `README.md` и `dashboard/README.md`.
- [x] 3.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
