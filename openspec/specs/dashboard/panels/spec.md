# Панели приложений Specification

## Purpose
Описывает контракт панелей, которые приложения отдают дашборду: дескриптор,
действия, элементы, автообновление и регистрацию панелей в приложении.

## Requirements

### Requirement: Каталог панелей
Приложение SHALL отдавать список панелей через `GET /dashboard/panels` и одну
панель через `GET /dashboard/panels/{panelId}` в формате JSON-дескриптора.

Дескриптор SHALL содержать `id`, `title`, `version`, `order`, `fields`,
`actions`, `elements`, `kind` и `refreshIntervalMs`.

#### Scenario: Открытие страницы «Управление»
- **WHEN** дашборд запрашивает `GET /dashboard/panels` у приложения
- **THEN** приложение возвращает все зарегистрированные обычные панели
- **AND** перед сериализацией вызывает `RenderAsync` каждой панели

#### Scenario: Чтение одной панели
- **WHEN** дашборд запрашивает `GET /dashboard/panels/CounterPanel`
- **THEN** приложение возвращает актуальный дескриптор только этой панели
- **AND** снова вызывает её `RenderAsync`

### Requirement: Действия панели
Приложение SHALL выполнять действие через
`POST /dashboard/panels/{panelId}/actions/{actionName}`.

SDK SHALL сначала записать значения из тела `values` в свойства панели, затем
вызвать `IDashboardPanel.ExecuteAsync(actionName)` и вернуть полный снимок
панели вместе с результатом.

#### Scenario: Успешное действие
- **WHEN** приходит `POST` с `values` и именем действия
- **THEN** значения формы записываются в свойства панели
- **AND** ответ содержит `success: true`, `panel` и `content`

#### Scenario: Неизвестное действие
- **WHEN** приходит имя действия, которое панель не поддерживает
- **THEN** приложение возвращает ошибку и не меняет состояние панели

### Requirement: Результат действия
Результат действия SHALL поддерживать типы `text`, `json` и `markdown`
(алиасы `md`, `text/markdown`, `application/json`).

Строка SHALL трактоваться как `text`, произвольный объект SHALL сериализоваться
в JSON, тип по умолчанию — `text`.

#### Scenario: Markdown-отчёт
- **WHEN** действие возвращает `DashboardContent.Markdown(...)`
- **THEN** ответ содержит `content.type: "markdown"`
- **AND** дашборд открывает результат в Markdown-viewer

### Requirement: Элементы панели
Панель SHALL поддерживать статические элементы `label`, `note`, `info` и
`warn`, которые передаются в массиве `elements`.

#### Scenario: Предупреждение на панели
- **WHEN** панель зарегистрирована с `.Warn("...")`
- **THEN** в дескрипторе есть элемент `{"type":"warn"}` с текстом и порядком
- **AND** UI показывает его над полями панели

### Requirement: Автообновление панели
Автообновление SHALL быть opt-in: без явного вызова `.AutoRefresh(...)` поле
`refreshIntervalMs` остаётся `null`.

При включённом автообновлении дашборд SHALL перечитывать панель по таймеру и
обновлять read-only поля и поля, которые пользователь ещё не редактировал.

#### Scenario: Живой счётчик
- **WHEN** панель зарегистрирована с `.AutoRefresh(TimeSpan.FromSeconds(1))`
- **THEN** в дескрипторе `refreshIntervalMs` равно `1000`
- **AND** значение обновляется без кнопки «Обновить»

#### Scenario: Действие выполняется
- **WHEN** на панели выполняется действие и кнопка находится в состоянии busy
- **THEN** автообновление этой панели пропускается

### Requirement: Поисковые панели
`SearchPanel<T>` SHALL использовать тот же контракт, что и `Panel<T>`, но
регистрироваться с `kind: "search"`.

Страница «Управление» SHALL показывать только `kind: "panel"`, страница
«Поиск» — только `kind: "search"`.

#### Scenario: Фильтр «Звонки»
- **WHEN** приложение регистрирует `SearchPanel<CallSearchPanel>("Звонки")`
- **THEN** в дескрипторе указан `kind: "search"`
- **AND** панель не появляется на странице «Управление»

### Requirement: Регистрация панелей
SDK SHALL поддерживать fluent-регистрацию и регистрацию по атрибутам
`[DashboardPanel]`, `[DashboardInput]`, `[DashboardAction]`.

Панель SHALL быть singleton, а доступ к полям и действиям SHALL компилироваться
в делегаты при регистрации; рефлексии в рантайме запроса быть не должно.

#### Scenario: Атрибутная регистрация
- **WHEN** приложение вызывает `builder.AddDashboardPanels<Program>()`
- **THEN** SDK находит размеченные панели в сборке и регистрирует их endpoints
