import { useQuery } from '@tanstack/react-query'
import { motion } from 'framer-motion'
import { useEffect, useRef } from 'react'
import { useTranslation } from 'react-i18next'
import gsap from 'gsap'
import { ScrollTrigger } from 'gsap/ScrollTrigger'
import { api } from '../../services/api'
import type { Skill } from '../../types/api'
import { FadeIn } from '../ui/Animation'

gsap.registerPlugin(ScrollTrigger)

function SkillCard({ s }: { s: Skill }) {
  const bar = useRef<HTMLDivElement>(null)
  useEffect(() => {
    const el = bar.current
    if (!el) return
    gsap.fromTo(
      el,
      { width: '0%' },
      {
        width: `${s.proficiency}%`,
        duration: 1.2,
        ease: 'power2.out',
        scrollTrigger: { trigger: el, start: 'top 90%' },
      },
    )
  }, [s.proficiency])

  return (
    <motion.div
      whileHover={{ scale: 1.03, y: -4 }}
      className="rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-4 shadow-sm"
    >
      <div className="flex items-center justify-between gap-2">
        <span className="font-medium text-[var(--color-text-primary)]">{s.name}</span>
        <span className="text-xs text-[var(--color-text-secondary)]">{s.category}</span>
      </div>
      <div className="mt-3 h-2 overflow-hidden rounded-full bg-[var(--color-bg-secondary)]">
        <div ref={bar} className="h-full rounded-full bg-[var(--color-accent)]" style={{ width: 0 }} />
      </div>
    </motion.div>
  )
}

export function Skills() {
  const { t } = useTranslation()
  const { data = [] } = useQuery({
    queryKey: ['skills'],
    queryFn: async () => (await api.get<Skill[]>('/skills')).data,
  })

  const groups = data.reduce<Record<string, Skill[]>>((acc, s) => {
    const k = s.category || 'other'
    acc[k] = acc[k] || []
    acc[k].push(s)
    return acc
  }, {})

  return (
    <section id="skills" className="py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <FadeIn>
          <h2 className="font-display text-3xl font-bold">{t('skills.title')}</h2>
        </FadeIn>
        <div className="mt-10 space-y-12">
          {Object.entries(groups).map(([cat, items]) => (
            <div key={cat}>
              <h3 className="mb-4 text-sm font-semibold uppercase tracking-wide text-[var(--color-text-secondary)]">{cat}</h3>
              <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                {items.map((s) => (
                  <SkillCard key={s.id} s={s} />
                ))}
              </div>
            </div>
          ))}
        </div>
      </div>
    </section>
  )
}
