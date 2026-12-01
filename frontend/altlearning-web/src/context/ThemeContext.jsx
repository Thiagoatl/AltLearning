import { createContext, useContext, useEffect, useState } from 'react';

const ThemeContext = createContext(null);

export function ThemeProvider({ children }) {
  const [themeMode, setThemeMode] = useState(
    () => localStorage.getItem('altlearning_theme') || 'system'
  );
  const [resolvedTheme, setResolvedTheme] = useState('light');

  useEffect(() => {
    const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');

    const applyTheme = () => {
      const next =
        themeMode === 'system'
          ? mediaQuery.matches
            ? 'dark'
            : 'light'
          : themeMode;
      setResolvedTheme(next);
      document.documentElement.setAttribute('data-bs-theme', next);
    };

    applyTheme();
    localStorage.setItem('altlearning_theme', themeMode);

    mediaQuery.addEventListener('change', applyTheme);
    return () => mediaQuery.removeEventListener('change', applyTheme);
  }, [themeMode]);

  return (
    <ThemeContext.Provider value={{ themeMode, resolvedTheme, setThemeMode }}>
      {children}
    </ThemeContext.Provider>
  );
}

export function useTheme() {
  return useContext(ThemeContext);
}
