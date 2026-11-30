# Spec Delta: dashboard/management

## ADDED Requirements

### Requirement: Viewer-поля в теле панели
Поля с `inputType: "markdown"` и `inputType: "json"` SHALL рендериться в теле
панели через `ContentViewer` (Markdown-viewer и JSON-viewer), а не как
однострочный `input`.

Такое поле SHALL занимать всю ширину строки полей, SHALL обновляться
автообновлением и SHALL NOT иметь внутреннюю прокрутку.

#### Scenario: Markdown-предупреждение
- **WHEN** панель содержит поле `markdown`
- **THEN** под его подписью отображается отрендеренный Markdown
- **AND** значение обновляется при автообновлении панели

#### Scenario: JSON-состояние
- **WHEN** панель содержит поле `json`
- **THEN** значение показывается JSON-viewer'ом с форматированием
