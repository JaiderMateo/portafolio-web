import { useQuery } from '@tanstack/react-query'
import { motion } from 'framer-motion'
import { useTranslation } from 'react-i18next'
import { api } from '../../services/api'
import type { Experience as Exp } from '../../types/api'
import { FadeIn } from '../ui/Animation'

export function Experience() {
  const { t } = useTranslation()
  const { data = [] } = useQuery({
    queryKey: ['experience'],
    queryFn: async () => (await api.get<Exp[]>('/experiences')).data,
  })

  return (
    <section id="experience" className="py-20">
      <div className="mx-auto max-w-3xl px-4 sm:px-6">
        <FadeIn>
          <h2 className="font-display text-3xl font-bold">{t('experience.title')}</h2>
        </FadeIn>
        <div className="relative mt-12 border-l border-[var(--color-border)] pl-8">
          {data.map((e, i) => (
            <motion.div
              key={e.id}
              initial={{ opacity: 0, x: -24 }}
              whileInView={{ opacity: 1, x: 0 }}
              viewport={{ once: true, amount: 0.3 }}
              transition={{ delay: i * 0.08 }}
              className="relative mb-12"
            >
              <span className="absolute -left-[9px] top-1 h-4 w-4 rounded-full bg-[var(--color-accent)]" aria-hidden />
              <div className="rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-5">
                <div className="flex flex-wrap items-baseline justify-between gap-2">
                  <h3 className="font-display text-lg font-semibold">{e.role}</h3>
                  <span className="text-xs text-[var(--color-text-secondary)]">
                    {e.startDate} — {e.current ? 'Present' : e.endDate}
                  </span>
                </div>
                <p className="mt-1 text-sm font-medium text-[var(--color-accent)]">{e.company}</p>
                <p className="mt-3 whitespace-pre-line text-sm text-[var(--color-text-secondary)]">{e.description}</p>
                <div className="mt-3 flex flex-wrap gap-1">
                  {e.techStack.map((x) => (
                    <span key={x} className="rounded-md bg-[var(--color-bg-secondary)] px-2 py-0.5 text-[10px]">
                      {x}
                    </span>
                  ))}
                </div>
              </div>
            </motion.div>
          ))}
        </div>
      </div>
    </section>
  )
}
