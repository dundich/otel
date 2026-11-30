# Spec Delta: dashboard/search

## ADDED Requirements

### Requirement: Viewer-поля фильтра
Read-only поля `markdown` и `json` SHALL NOT попадать в строку фильтра.

Они SHALL отображаться над результатами поиска через соответствующий
`ContentViewer` и SHALL NOT участвовать в query string, parameters запроса и
обратной отправке значений.

#### Scenario: Markdown над результатами
- **WHEN** выбран фильтр, у панели которого есть поле `markdown`
- **THEN** отрендеренный Markdown показан над результатами
- **AND** его имени нет в URL поиска
