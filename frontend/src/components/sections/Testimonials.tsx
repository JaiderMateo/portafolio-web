import { useQuery } from '@tanstack/react-query'
import { AnimatePresence, motion } from 'framer-motion'
import { useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { api } from '../../services/api'
import type { Testimonial as T } from '../../types/api'
import { FadeIn } from '../ui/Animation'

export function Testimonials() {
  const { t } = useTranslation()
  const { data = [] } = useQuery({
    queryKey: ['testimonials'],
    queryFn: async () => (await api.get<T[]>('/testimonials')).data,
  })
  const [idx, setIdx] = useState(0)
  const [paused, setPaused] = useState(false)

  useEffect(() => {
    if (paused || !data.length) return
    const id = window.setInterval(() => setIdx((i) => (i + 1) % data.length), 5000)
    return () => window.clearInterval(id)
  }, [data.length, paused])

  const cur = data[idx]

  return (
    <section id="testimonials" className="bg-[var(--color-bg-secondary)] py-20" aria-roledescription="carrusel" aria-live="polite">
      <div className="mx-auto max-w-4xl px-4 sm:px-6">
        <FadeIn>
          <h2 className="font-display text-3xl font-bold">{t('testimonials.title')}</h2>
        </FadeIn>
        <div
          className="relative mt-10"
          onMouseEnter={() => setPaused(true)}
          onMouseLeave={() => setPaused(false)}
        >
          <AnimatePresence mode="wait">
            {cur ? (
              <motion.figure
                key={cur.id}
                initial={{ opacity: 0, y: 12 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -12 }}
                transition={{ duration: 0.35 }}
                className="rounded-3xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-8 shadow-sm"
              >
                <div className="flex items-center gap-4">
                  {cur.avatarUrl ? (
                    <img src={cur.avatarUrl} alt="" className="h-14 w-14 rounded-full object-cover" width={56} height={56} />
                  ) : (
                    <div className="flex h-14 w-14 items-center justify-center rounded-full bg-[var(--color-accent)] text-lg font-bold text-white" aria-hidden>
                      {cur.name.slice(0, 1)}
                    </div>
                  )}
                  <div>
                    <figcaption className="font-semibold">{cur.name}</figcaption>
                    <p className="text-sm text-[var(--color-text-secondary)]">
                      {cur.role} · {cur.company}
                    </p>
                    <p className="mt-1 text-amber-400" aria-label={`${cur.rating} de 5`}>
                      {'★'.repeat(cur.rating)}
                      <span className="sr-only">{cur.rating} / 5</span>
                    </p>
                  </div>
                </div>
                <blockquote className="mt-6 text-[var(--color-text-secondary)]">“{cur.content}”</blockquote>
              </motion.figure>
            ) : null}
          </AnimatePresence>
          <div className="mt-6 flex items-center justify-center gap-3">
            <button
              type="button"
              className="rounded-lg border border-[var(--color-border)] px-3 py-1 text-sm"
              aria-label="Anterior"
              onClick={() => setIdx((i) => (i - 1 + data.length) % data.length)}
            >
              ‹
            </button>
            <div className="flex gap-1">
              {data.map((_, i) => (
                <button
                  key={i}
                  type="button"
                  aria-label={`Ir al testimonio ${i + 1}`}
                  className={`h-2 w-2 rounded-full ${i === idx ? 'bg-[var(--color-accent)]' : 'bg-[var(--color-border)]'}`}
                  onClick={() => setIdx(i)}
                />
              ))}
            </div>
            <button
              type="button"
              className="rounded-lg border border-[var(--color-border)] px-3 py-1 text-sm"
              aria-label="Siguiente"
              onClick={() => setIdx((i) => (i + 1) % data.length)}
            >
              ›
            </button>
          </div>
        </div>
      </div>
    </section>
  )
}
