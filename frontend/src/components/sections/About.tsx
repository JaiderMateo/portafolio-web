import { useQuery } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'
import { api } from '../../services/api'
import { FadeIn } from '../ui/Animation'

export function About() {
  const { t } = useTranslation()
  const { data } = useQuery({
    queryKey: ['settings'],
    queryFn: async () => (await api.get<Record<string, unknown>>('/settings')).data,
  })

  const about = (data?.about as { bio?: string[]; stats?: Record<string, number> }) || {}
  const bio =
    about.bio ||
    ([
      'Desarrollador full stack senior con foco en sistemas distribuidos, UX impecable y entrega continua.',
      'Experiencia liderando equipos y productos desde la idea hasta producción en la nube.',
    ] as string[])
  const stats = about.stats || { years: 10, projects: 45, tech: 25, countries: 6 }
  const cards = [
    { label: 'Years', value: stats.years ?? 10 },
    { label: 'Projects', value: stats.projects ?? 40 },
    { label: 'Technologies', value: stats.tech ?? 20 },
    { label: 'Countries', value: stats.countries ?? 5 },
  ]

  return (
    <section id="about" className="bg-[var(--color-bg-secondary)] py-20">
      <div className="mx-auto grid max-w-6xl gap-10 px-4 sm:grid-cols-2 sm:px-6">
        <FadeIn>
          <h2 className="font-display text-3xl font-bold text-[var(--color-text-primary)]">{t('about.title')}</h2>
          <div className="mt-4 space-y-4 text-[var(--color-text-secondary)]">
            {bio.map((p) => (
              <p key={p.slice(0, 32)}>{p}</p>
            ))}
          </div>
          <a
            href="/cv.pdf"
            className="mt-6 inline-flex rounded-xl border border-[var(--color-border)] px-4 py-2 text-sm font-medium text-[var(--color-text-primary)] transition hover:border-[var(--color-accent)]"
          >
            {t('about.cv')}
          </a>
        </FadeIn>
        <FadeIn delay={0.1}>
          <div className="grid grid-cols-2 gap-4">
            {cards.map((c) => (
              <div key={c.label} className="rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-6 shadow-sm transition hover:-translate-y-1 hover:shadow-lg">
                <div className="font-display text-3xl font-bold text-[var(--color-accent)]">
                  {c.value}+
                </div>
                <div className="mt-1 text-sm text-[var(--color-text-secondary)]">{c.label}</div>
              </div>
            ))}
          </div>
        </FadeIn>
      </div>
    </section>
  )
}
