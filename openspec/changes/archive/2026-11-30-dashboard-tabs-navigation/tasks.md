# Tasks: вкладки в меню навигации

## 1. Меню

- [x] 1.1 Заменить в `GetMobileNavMenuEntries` ссылки на репозиторий, горячие клавиши, документацию и агентов ИИ пунктами вкладок.
- [x] 1.2 Добавить пункты Журналы, Трассировки, Метрики, Управление, Поиск и (при наличии корней) Файлы с иконками, `LinkMatchRegex` и active-иконками.
- [x] 1.3 Оставить «Уведомления» и «Параметры».

## 2. Локализация

- [x] 2.1 В `StructuredLogs.ru.xlf` заменить `StructuredLogsHeader` на «Журналы» и `StructuredLogsPageTitle` на «Журналы: {0}».
- [x] 2.2 В `Layout.ru.xlf` заменить `NavMenuStructuredLogsTab` на «Журналы».

## 3. Проверка

- [x] 3.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false` на .NET 11.
- [x] 3.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 3.3 В UI на ширине < 768 px: меню содержит вкладки, нет четырёх сайтовых ссылок, переход в «Файлы» работает, активный пункт подсвечен.
- [x] 3.4 На русском языке вкладка и заголовок — «Журналы», title — «Журналы: РА-Монитор».
- [x] 3.5 `docker compose config`, `dotnet build OtelDemo.slnx -c Release`, `node --check src/OtlpJsTest/server.js`.

## 4. Документация

- [x] 4.1 Обновить `README.md` (таблица вкладок и схема навигации).
- [x] 4.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
