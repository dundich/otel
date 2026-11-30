// Навигация по группам панелей на странице «Управление»:
// подсветка активной группы при прокрутке и плавный скролл к секции.

let state;

export function initGroupNav(navSelector, contentSelector) {
    state?.cleanup();

    const nav = document.querySelector(navSelector);
    const content = document.querySelector(contentSelector);
    if (!nav || !content) {
        state = undefined;
        return false;
    }

    const links = new Map(
        [...nav.querySelectorAll('[data-group-target]')]
            .map(link => [link.dataset.groupTarget, link]));

    const sections = [...links.keys()]
        .map(anchor => content.querySelector(`#${CSS.escape(anchor)}`))
        .filter(section => section);

    if (sections.length === 0) {
        state = undefined;
        return false;
    }

    let frame = 0;

    const setActive = anchor => {
        for (const [key, link] of links) {
            const isActive = key === anchor;
            link.classList.toggle('is-active', isActive);
            if (isActive) {
                link.setAttribute('aria-current', 'true');
            } else {
                link.removeAttribute('aria-current');
            }
        }
    };

    const updateActive = () => {
        frame = 0;

        const contentTop = content.getBoundingClientRect().top;
        let current = sections[0];

        for (const section of sections) {
            // Секция становится активной, когда её заголовок доходит до верха контента.
            if (section.getBoundingClientRect().top - contentTop <= 16) {
                current = section;
            }
        }

        // Короткая последняя группа не доходит до верха — подсвечиваем её у конца списка.
        const scrollable = content.scrollHeight > content.clientHeight + 4;
        if (scrollable && content.scrollTop + content.clientHeight >= content.scrollHeight - 4) {
            current = sections[sections.length - 1];
        }

        setActive(current.id);
    };

    const scheduleUpdate = () => {
        if (frame === 0) {
            frame = requestAnimationFrame(updateActive);
        }
    };

    // Сворачивание секции меняет высоту контента без события scroll.
    const onToggle = event => {
        if (event.target instanceof HTMLDetailsElement && content.contains(event.target)) {
            scheduleUpdate();
        }
    };

    content.addEventListener('scroll', scheduleUpdate, { passive: true });
    content.addEventListener('toggle', onToggle, true);
    window.addEventListener('resize', scheduleUpdate);

    state = {
        content,
        scrollTo(anchor, behavior = 'smooth') {
            const section = content.querySelector(`#${CSS.escape(anchor)}`);
            if (!section) {
                return false;
            }

            const top = section.getBoundingClientRect().top
                - content.getBoundingClientRect().top
                + content.scrollTop
                - 8;

            content.scrollTo({ top, behavior });
            setActive(anchor);
            return true;
        },
        cleanup() {
            content.removeEventListener('scroll', scheduleUpdate);
            content.removeEventListener('toggle', onToggle, true);
            window.removeEventListener('resize', scheduleUpdate);
            if (frame !== 0) {
                cancelAnimationFrame(frame);
                frame = 0;
            }
            state = undefined;
        }
    };

    updateActive();
    return true;
}

// Свернуть/развернуть все группы и панели страницы. Состояние живёт в DOM:
// `<details open>` — статический атрибут разметки, поэтому Blazor не
// перезаписывает его при автообновлении.
export function setAllExpanded(contentSelector, expanded) {
    const content = document.querySelector(contentSelector);
    if (!content) {
        return 0;
    }

    const details = [...content.querySelectorAll('details')];
    for (const item of details) {
        item.open = expanded;
    }

    return details.length;
}

export function scrollToGroup(anchor) {
    return state?.scrollTo(anchor) ?? false;
}

export function disposeGroupNav() {
    state?.cleanup();
    state = undefined;
}
