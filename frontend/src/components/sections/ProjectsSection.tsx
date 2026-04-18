import { useQuery } from '@tanstack/react-query'
import { motion } from 'framer-motion'
import { useMemo, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { Link } from 'react-router-dom'
import { api } from '../../services/api'
import type { Project } from '../../types/api'
import { FadeIn } from '../ui/Animation'

export function ProjectsSection() {
  const { t } = useTranslation()
  const { data = [] } = useQuery({
    queryKey: ['projects-home'],
    queryFn: async () => (await api.get<Project[]>('/projects')).data,
  })

  const techs = useMemo(() => {
    const set = new Set<string>()
    data.forEach((p) => p.techStack.forEach((x) => set.add(x)))
    return [...set].slice(0, 12)
  }, [data])

  const [sel, setSel] = useState<string[]>([])

  const filtered = useMemo(() => {
    if (!sel.length) return data
    return data.filter((p) => sel.every((t) => p.techStack.includes(t)))
  }, [data, sel])

  const toggle = (x: string) => setSel((s) => (s.includes(x) ? s.filter((y) => y !== x) : [...s, x]))

  return (
    <section id="projects" className="bg-[var(--color-bg-secondary)] py-20">
      <div className="mx-auto max-w-6xl px-4 sm:px-6">
        <FadeIn>
          <h2 className="font-display text-3xl font-bold">{t('projects.title')}</h2>
          <div className="mt-4 flex flex-wrap gap-2" role="group" aria-label="Filtros">
            {techs.map((x) => (
              <button
                key={x}
                type="button"
                onClick={() => toggle(x)}
                className={`rounded-full border px-3 py-1 text-xs ${sel.includes(x) ? 'border-[var(--color-accent)] bg-[var(--color-accent)] text-white' : 'border-[var(--color-border)]'}`}
              >
                {x}
              </button>
            ))}
          </div>
        </FadeIn>
        <div className="mt-10 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {filtered.map((p) => (
            <motion.article
              key={p.id}
              layout
              whileHover={{ y: -6 }}
              className="group relative overflow-hidden rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] shadow-sm"
            >
              <Link to={`/projects/${p.slug}`} className="block">
                {p.imageUrl ? (
                  <img src={p.imageUrl} alt={p.title} width={640} height={360} loading="lazy" className="h-44 w-full object-cover" />
                ) : (
                  <div className="h-44 w-full bg-gradient-to-br from-indigo-500/30 to-slate-800/40" />
                )}
                <div className="p-4">
                  <h3 className="font-display text-lg font-semibold">{p.title}</h3>
                  <p className="mt-2 line-clamp-2 text-sm text-[var(--color-text-secondary)]">{p.description}</p>
                  <div className="mt-3 flex flex-wrap gap-1">
                    {p.techStack.slice(0, 4).map((x) => (
                      <span key={x} className="rounded-md bg-[var(--color-bg-secondary)] px-2 py-0.5 text-[10px]">
                        {x}
                      </span>
                    ))}
                  </div>
                </div>
                <div className="pointer-events-none absolute inset-0 flex items-end bg-gradient-to-t from-black/70 to-transparent p-4 opacity-0 transition group-hover:pointer-events-none group-hover:opacity-100">
                  <p className="text-sm text-white line-clamp-4">{p.longDescription || p.description}</p>
                </div>
              </Link>
            </motion.article>
          ))}
        </div>
      </div>
    </section>
  )
}
