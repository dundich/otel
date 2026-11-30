# Tasks: сайдбар групп на странице «Управление»

## 1. Разметка и стили

- [x] 1.1 Обернуть контент «Управления» в `.management-layout` и добавить справа `<nav class="management-nav">` со списком групп и количеством панелей.
- [x] 1.2 Вычислять `GroupedStates` один раз на рендер и использовать индекс группы в `id` секции и в `data-group-target` кнопки сайдбара.
- [x] 1.3 Добавить стили колонок, ссылок и активного состояния в `Management.razor.css`; скрыть сайдбар при ширине ≤ 960 px.

## 2. Прокрутка и подсветка

- [x] 2.1 Добавить collocated `Management.razor.js`: `initGroupNav`, `scrollToGroup`, `disposeGroupNav`.
- [x] 2.2 Считать активной последнюю секцию, заголовок которой прошёл верх контента; у конца списка — последнюю группу; игнорировать подсказку у конца, если контент не прокручивается.
- [x] 2.3 Пересчитывать подсветку при `scroll`, `resize` и `toggle` секций.
- [x] 2.4 Инициализировать модуль из `OnAfterRenderAsync` только при изменении набора групп; вызывать `scrollToGroup` из `ScrollToGroupAsync`; освобождать модуль в `DisposeAsync`.
- [x] 2.5 Захватить `anchor` в локальную переменную, чтобы обработчик не использовал счётчик цикла.

## 3. Проверка

- [x] 3.1 Собрать `dotnet build dashboard/host/RaMonitor.Host.csproj -c Release -p:PublishAot=false` на .NET 11.
- [x] 3.2 Пересобрать `aspire-dashboard` и перезапустить контейнер.
- [x] 3.3 Проверить в UI на `http://localhost:18888/management`: сайдбар справа, клик прокручивает к группе, подсветка меняется при прокрутке, сайдбар скрыт на узком экране, ошибок в консоли нет.
- [x] 3.4 `docker compose config` и проверка, что контракты app1/app2/JS не менялись.

## 4. Документация

- [x] 4.1 Обновить `README.md`, `dashboard/README.md` и `docs/presentation.md`.
- [x] 4.2 `npx -y @fission-ai/openspec@2.2.0 validate --specs` и `validate --changes`.

## Workflow follow-up

- Archive the change after verification and review.
