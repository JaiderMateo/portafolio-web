import { useTranslation } from 'react-i18next'

export function Footer() {
  const { t } = useTranslation()
  return (
    <footer className="border-t border-[var(--color-border)] bg-[var(--color-bg-secondary)] py-10 text-center text-sm text-[var(--color-text-secondary)]" role="contentinfo">
      <p>&copy; {new Date().getFullYear()} · {t('footer.rights')}</p>
    </footer>
  )
}
