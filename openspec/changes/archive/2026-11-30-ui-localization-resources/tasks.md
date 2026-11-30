# Tasks: все строки UI — в ресурсах

## 1. Ресурс

- [x] 1.1 Добавить `Resources/RaMonitorStrings.resx` (английский источник) и маркер-класс `RaMonitorStrings.cs`.
- [x] 1.2 Сгенерировать `Resources/xlf/RaMonitorStrings.*.xlf` через `-t:UpdateXlf`.
- [x] 1.3 Заполнить `RaMonitorStrings.ru.xlf` (`state="translated"`).

## 2. Кастомные экраны

- [x] 2.1 Перевести `Management.razor`/`.cs` на `IStringLocalizer<RaMonitorStrings>` (тулбар, статусы, ошибки, счётчик панелей с One/Few/Many).
- [x] 2.2 Перевести `Search.razor`/`.cs` (фильтр, сброс, пустые состояния, результаты, длительность).
- [x] 2.3 Перевести `FileBrowser.razor`/`.cs` (тулбар, ошибки, «Папка», чтение файла).
- [x] 2.4 Перевести `ResourcesLayout.GetTabs`, `MobileNavMenu` и `FileBrowserRootService.Title`.

## 3. Правила архитектуры

- [x] 3.1 Добавить раздел о локализации в `AGENTS.md`.
- [x] 3.2 Добавить раздел «Локализация» в `dashboard/README.md`.
- [x] 3.3 Добавить ограничение в `openspec/config.yaml`.

## 4. Проверка

- [x] 4.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false` (проверяет синхронность resx/xlf).
- [x] 4.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 4.3 Проверить `ru`: «Управление», «Группы», «1 панель/2 панели», «Фильтр», «Вернуть значения фильтра», «В файлах «Файлы»/«Маска файлов».
- [x] 4.4 Проверить `en`: `Management`, `Groups`, `1 panel/2 panels`, `Filter`, `Reset filter values`, `Files`, `File mask`.
- [x] 4.5 Убедиться, что в кастомных `.razor`/`.cs` нет пользовательских литералов (кроме распознавания label из данных).
- [x] 4.6 `docker compose config`, `dotnet build OtelDemo.slnx -c Release`, `node --check`.

## Workflow follow-up

- Archive the change after verification and review.
