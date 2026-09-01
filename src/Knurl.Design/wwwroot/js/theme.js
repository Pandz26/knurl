const storageKey = 'knurl-theme';

function applyTheme(theme) {
    if (theme === 'light' || theme === 'dark') {
        document.documentElement.setAttribute('data-theme', theme);
    } else {
        document.documentElement.removeAttribute('data-theme');
    }
}

// Applies any stored explicit theme choice and returns the theme actually in effect
// ('light' or 'dark'), resolving system preference when nothing has been chosen yet.
export function initTheme() {
    const stored = localStorage.getItem(storageKey);
    applyTheme(stored);

    if (stored === 'light' || stored === 'dark') return stored;
    return window.matchMedia('(prefers-color-scheme: light)').matches ? 'light' : 'dark';
}

export function setTheme(theme) {
    localStorage.setItem(storageKey, theme);
    applyTheme(theme);
}
