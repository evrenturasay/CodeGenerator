import { useEffect, useState } from "react";

type Theme = "light" | "dark";

const storageKey = "codegen-theme";

// Sayfa ilk açılırken index.html'deki küçük betik temayı zaten uygular; burada oradan okunur.
function currentTheme(): Theme {
    return document.documentElement.getAttribute("data-bs-theme") === "dark" ? "dark" : "light";
}

// Açık / koyu tema düğmesi. Seçim tarayıcıda saklanır; Bootstrap 5.3'ün data-bs-theme özelliği kullanılır.
export function ThemeToggle() {
    const [theme, setTheme] = useState<Theme>(currentTheme);

    useEffect(() => {
        document.documentElement.setAttribute("data-bs-theme", theme);
        localStorage.setItem(storageKey, theme);
    }, [theme]);

    const next = theme === "dark" ? "light" : "dark";

    return (
        <button type="button" className="btn-icon theme-toggle" onClick={() => setTheme(next)}
                title={`Switch to ${next} mode`} aria-label={`Switch to ${next} mode`}>
            <i className={`bi bi-${theme === "dark" ? "sun" : "moon-stars"}`}></i>
        </button>
    );
}
