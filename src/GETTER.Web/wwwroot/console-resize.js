(() => {
    const MIN = 10;
    const MAX = 400;
    const KEY = 'getter.consoleHeight';

    const clamp = h => Math.min(Math.max(h, MIN), MAX);
    const apply = h => document.documentElement.style.setProperty('--console-h', h + 'px');

    // przywróć zapamiętaną wysokość
    try {
        const saved = parseInt(localStorage.getItem(KEY), 10);
        if (!Number.isNaN(saved)) apply(clamp(saved));
    } catch { }

    // delegacja na document: działa mimo przerysowań Blazora
    document.addEventListener('pointerdown', e => {
        const handle = e.target.closest('.cb-resizer');
        if (!handle) return;

        const bar = handle.closest('.ConsoleBar');
        const startY = e.clientY;
        const startH = bar.getBoundingClientRect().height;

        handle.setPointerCapture(e.pointerId);
        document.body.classList.add('is-resizing');

        const onMove = ev => apply(clamp(startH + (startY - ev.clientY)));
        const onUp = ev => {
            handle.releasePointerCapture(ev.pointerId);
            handle.removeEventListener('pointermove', onMove);
            handle.removeEventListener('pointerup', onUp);
            handle.removeEventListener('pointercancel', onUp);
            document.body.classList.remove('is-resizing');
            try { localStorage.setItem(KEY, Math.round(bar.getBoundingClientRect().height)); } catch { }
        };

        handle.addEventListener('pointermove', onMove);
        handle.addEventListener('pointerup', onUp);
        handle.addEventListener('pointercancel', onUp);
        e.preventDefault();
    });
})();