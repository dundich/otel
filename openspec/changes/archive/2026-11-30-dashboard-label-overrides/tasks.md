# Tasks: подписи из конфигурации

- [x] 1.1 Добавить `DashboardLabelService` с приоритетом «скаляр → культура → Default → ресурс».
- [x] 1.2 Зарегистрировать сервис в DI дашборда.
- [x] 1.3 Перевести вкладки сайта (`StructuredLogs`, `Traces`, `Metrics`, `Management`, `Search`, `Files`) на сервис.
- [x] 1.4 Перевести мобильное меню на те же подписи.
- [x] 1.5 Перевести заголовки страниц «Управление», «Поиск», «Файлы».
- [x] 1.6 Перевести подвкладку `Panels` и группы `ManagementGroup`/`SearchGroup`.
- [x] 1.7 Сохранить fallback `Dashboard:Files:Title` для вкладки «Файлы».
- [x] 1.8 Описать ключи, формы и приоритеты в `docs/di.md` и `dashboard/README.md`.
- [x] 1.9 Проверить скаляр (`Management=Контроль` во всех культурах) и структуру (`Search:ru`) во временном Compose-override.
- [x] 1.10 Собрать .NET 11 и пересобрать контейнер; проверить, что без override подписи прежние.

## Workflow follow-up

- Archive the change after verification and review.
