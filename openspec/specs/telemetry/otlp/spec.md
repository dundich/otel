# OTLP-телеметрия Specification

## Purpose
Описывает приём телеметрии дашбордом и отправку метрик приложениями через
OTLP/gRPC и OTLP/HTTP, включая метрики счётчиков.

## Requirements

### Requirement: Приём OTLP
Дашборд SHALL принимать OTLP/gRPC на порту `18889` (внутри контейнера `4317`)
и OTLP/HTTP на порту `18890` (внутри контейнера `4318`).

#### Scenario: Метрики .NET-приложений
- **WHEN** `app1` или `app2` отправляет OTLP/gRPC на `aspire-dashboard:18889`
- **THEN** метрики и логи появляются на вкладках Metrics и Structured logs

### Requirement: Метрики счётчиков
`app2` SHALL публиковать метрики `app2.counter.value` и
`app2.counter.increments`; `otlp-js-test` SHALL публиковать
`js.counter.value`.

#### Scenario: Значение JS-счётчика
- **WHEN** `otlp-js-test` отправляет `js.counter.value` через OTLP/HTTP
- **THEN** метрика отображается в Metrics для сервиса `otlp-js-test`

### Requirement: OTLP/HTTP JSON
`otlp-js-test` SHALL отправлять метрики методом `POST` на `/v1/metrics` с
заголовком `Content-Type: application/json`.

#### Scenario: Отправка из Node.js
- **WHEN** JS-приложение отправляет батч метрик на
  `http://aspire-dashboard:18890/v1/metrics`
- **THEN** дашборд принимает запрос и обновляет значение метрики

### Requirement: Логи приложений
Логи приложений SHALL попадать в Structured logs как через stdout контейнера,
так и через OTLP.

#### Scenario: Тик счётчика app2
- **WHEN** app2 выполняет тик счётчика
- **THEN** в Structured logs появляется Info-запись `🔢 COUNTER TICK value=… step=…`
