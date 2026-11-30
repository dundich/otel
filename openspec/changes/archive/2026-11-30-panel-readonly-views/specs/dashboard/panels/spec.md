# Spec Delta: dashboard/panels

## ADDED Requirements

### Requirement: Read-only viewer-поля
Панель SHALL поддерживать display-only поля `markdown` и `json`, которые
передаются в `fields` с `inputType: "markdown"` и `inputType: "json"`.

Для таких полей SHALL быть достаточно публичного геттера; значение SHALL NOT
отправляться обратно в приложение при выполнении действия.

Значение JSON-поля SHALL передаваться строкой: объект сериализуется в
отформатированный JSON, строка SHALL использоваться как есть.

#### Scenario: Markdown через билдер
- **WHEN** панель зарегистрирована с `.Markdown(p => p.Text, "Предупреждение")`
- **THEN** дескриптор содержит поле с `inputType: "markdown"`
- **AND** свойству `Text` достаточно публичного геттера

#### Scenario: JSON через атрибут
- **WHEN** свойство размечено `[DashboardInput("Состояние", DashboardInputType.Json)]`
- **THEN** дескриптор содержит поле с `inputType: "json"`
- **AND** объект сериализуется в отформатированный JSON

#### Scenario: Действие не отправляет display-only
- **WHEN** пользователь нажимает кнопку действия
- **THEN** значения `markdown` и `json` полей не попадают в `values`
