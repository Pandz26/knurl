// Small DOM helpers Blazor has no built-in for.

/** Clicks an element - used to open a hidden file input from a menu item. */
export function clickElement(element) {
    if (element) element.click();
}
