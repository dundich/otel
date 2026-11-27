# Service Registry Specification

## Purpose
Описывает саморегистрацию приложений в дашборде, heartbeat и удаление
устаревших записей, чтобы страница «Управление» находила источники панелей.

## Requirements

### Requirement: Регистрация приложения
Приложение SHALL регистрировать себя через `POST /api/registry/register`,
передавая имя, `InternalUrl` и `PublicUrl`.

#### Scenario: Старт приложения
- **WHEN** `app1` стартует с `Dashboard__RegistryUrl`
- **THEN** он отправляет `POST /api/registry/register`
- **AND** дашборд добавляет запись `app1` в registry

### Requirement: Heartbeat
Приложение SHALL отправлять `POST /api/registry/heartbeat` не реже чем каждые
10 секунд.

#### Scenario: Работающее приложение
- **WHEN** приложение работает дольше 10 секунд
- **THEN** дашборд продлевает его запись по heartbeat

### Requirement: Истечение записей
Дашборд SHALL удалять записи без heartbeat дольше 45 секунд.

#### Scenario: Приложение остановлено
- **WHEN** приложение не отправляет heartbeat 45 секунд
- **THEN** дашборд удаляет его из registry
- **AND** страница «Управление» перестаёт опрашивать его панели

### Requirement: Аккуратное удаление
При остановке приложение SHALL пытаться удалить свою запись через
`DELETE /api/registry/{id}`.

#### Scenario: Штатная остановка
- **WHEN** приложение корректно завершает работу
- **THEN** дашборд удаляет его запись сразу, не дожидаясь истечения

### Requirement: Хранение состояния
Registry SHALL храниться в памяти процесса дашборда.

#### Scenario: Несколько реплик дашборда
- **WHEN** запущено несколько реплик дашборда
- **THEN** для общего registry требуется внешний store (Redis/Postgres)
