import { create } from 'zustand'
import { persist } from 'zustand/middleware'

type Lang = 'es' | 'en'

type UiState = {
  theme: 'light' | 'dark'
  lang: Lang
  setTheme: (t: 'light' | 'dark') => void
  toggleTheme: () => void
  setLang: (l: Lang) => void
}

export const useUiStore = create<UiState>()(
  persist(
    (set, get) => ({
      theme: 'light',
      lang: 'es',
      setTheme: (theme) => {
        document.documentElement.classList.toggle('dark', theme === 'dark')
        set({ theme })
      },
      toggleTheme: () => {
        const next = get().theme === 'dark' ? 'light' : 'dark'
        document.documentElement.classList.toggle('dark', next === 'dark')
        set({ theme: next })
      },
      setLang: (lang) => set({ lang }),
    }),
    { name: 'portfolio-ui', partialize: (s) => ({ theme: s.theme, lang: s.lang }) },
  ),
)

// hydrate theme class on load
const stored = localStorage.getItem('portfolio-ui')
if (stored) {
  try {
    const p = JSON.parse(stored) as { state?: { theme?: string } }
    if (p.state?.theme === 'dark') document.documentElement.classList.add('dark')
  } catch {
    /* ignore */
  }
}
