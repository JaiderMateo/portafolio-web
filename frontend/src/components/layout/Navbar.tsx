import { motion } from 'framer-motion'
import { useTranslation } from 'react-i18next'
import { Link, NavLink } from 'react-router-dom'
import { useUiStore } from '../../store/useUiStore'

const linkCls = ({ isActive }: { isActive: boolean }) =>
  `rounded-lg px-3 py-2 text-sm font-medium transition-colors ${isActive ? 'bg-[var(--color-accent)] text-white' : 'text-[var(--color-text-secondary)] hover:text-[var(--color-text-primary)]'}`

export function Navbar() {
  const { t, i18n } = useTranslation()
  const { theme, toggleTheme, lang, setLang } = useUiStore()

  return (
    <motion.header
      initial={{ y: -12, opacity: 0 }}
      animate={{ y: 0, opacity: 1 }}
      className="sticky top-0 z-50 border-b border-[var(--color-border)] bg-[var(--color-bg-primary)]/80 backdrop-blur-md"
      role="banner"
    >
      <div className="mx-auto flex max-w-6xl items-center justify-between gap-4 px-4 py-3 sm:px-6">
        <Link to="/" className="font-display text-lg font-bold text-[var(--color-text-primary)]">
          Portfolio
        </Link>
        <nav className="hidden items-center gap-1 md:flex" aria-label="Principal">
          <NavLink to="/" end className={linkCls}>
            {t('nav.home')}
          </NavLink>
          <NavLink to="/projects" className={linkCls}>
            {t('nav.projects')}
          </NavLink>
          <NavLink to="/blog" className={linkCls}>
            {t('nav.blog')}
          </NavLink>
          <a href="/#contact" className={linkCls({ isActive: false })}>
            {t('nav.contact')}
          </a>
          <NavLink to="/admin/login" className={linkCls}>
            {t('nav.admin')}
          </NavLink>
        </nav>
        <div className="flex items-center gap-2">
          <button
            type="button"
            className="rounded-lg border border-[var(--color-border)] px-2 py-1 text-xs font-medium"
            onClick={() => {
              const next = lang === 'es' ? 'en' : 'es'
              setLang(next)
              void i18n.changeLanguage(next)
            }}
            aria-label="Idioma"
          >
            {lang.toUpperCase()}
          </button>
          <button
            type="button"
            className="rounded-lg border border-[var(--color-border)] px-2 py-1 text-xs"
            onClick={() => toggleTheme()}
            aria-label={theme === 'dark' ? 'Modo claro' : 'Modo oscuro'}
          >
            {theme === 'dark' ? 'Light' : 'Dark'}
          </button>
        </div>
      </div>
    </motion.header>
  )
}
