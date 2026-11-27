# otlp-js-test Specification

## Purpose
Описывает минимальное Node.js-приложение без npm-зависимостей, которое
демонстрирует OTLP/HTTP, саморегистрацию и собственную панель.

## Requirements

### Requirement: HTTP-эндпоинты
Приложение SHALL отдавать `GET /api/state` с текущим значением счётчика и
`GET /healthz` для проверки живости.

#### Scenario: Проверка состояния
- **WHEN** клиент запрашивает `GET /api/state`
- **THEN** ответ содержит текущее значение счётчика в JSON

### Requirement: Счётчик
Приложение SHALL увеличивать свой счётчик каждую секунду.

#### Scenario: Рост значения
- **WHEN** приложение работает несколько секунд
- **THEN** значение в `/api/state` монотонно растёт

### Requirement: Саморегистрация
Приложение SHALL регистрироваться в дашборде как `otlp-js-test` и повторять
регистрацию каждые 10 секунд.

#### Scenario: Рестарт дашборда
- **WHEN** дашборд перезапускается и теряет registry
- **THEN** JS-приложение повторяет `register` и снова появляется в registry

### Requirement: Панель
Приложение SHALL отдавать `GET /dashboard/panels` и
`GET /dashboard/panels/JsCounterPanel`.

Дескриптор панели SHALL содержать `kind: "panel"`, `refreshIntervalMs: 1000`,
элемент `label` с текстом «все будет Js» и read-only поле текущего значения.

#### Scenario: Автообновление панели
- **WHEN** открыта страница «Управление» с панелью `JsCounterPanel`
- **THEN** значение обновляется раз в секунду без кнопки «Обновить»

### Requirement: Конфигурация
Приложение SHALL настраиваться переменными `PORT`, `SERVICE_NAME`,
`SERVICE_INTERNAL_URL`, `SERVICE_PUBLIC_URL`, `OTEL_EXPORTER_OTLP_ENDPOINT` и
`DASHBOARD_REGISTRY_URL`.

#### Scenario: Публичный адрес
- **WHEN** задан `SERVICE_PUBLIC_URL=http://localhost:8083`
- **THEN** этот адрес показывается в «Управлении» как публичный
