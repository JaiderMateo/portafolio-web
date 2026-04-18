import { useQuery } from '@tanstack/react-query'
import { motion } from 'framer-motion'
import { useMemo, useState } from 'react'
import { Helmet } from 'react-helmet-async'
import { Link, useSearchParams } from 'react-router-dom'
import { api } from '../services/api'
import type { Project } from '../types/api'

export function ProjectsPage() {
  const [params, setParams] = useSearchParams()
  const techParam = params.get('tech')
  const initial = techParam ? techParam.split(',').filter(Boolean) : []
  const [sel, setSel] = useState<string[]>(initial)

  const { data = [] } = useQuery({
    queryKey: ['projects'],
    queryFn: async () => (await api.get<Project[]>('/projects')).data,
  })

  const techs = useMemo(() => {
    const set = new Set<string>()
    data.forEach((p) => p.techStack.forEach((x) => set.add(x)))
    return [...set].sort()
  }, [data])

  const toggle = (x: string) => {
    setSel((s) => {
      const next = s.includes(x) ? s.filter((y) => y !== x) : [...s, x]
      const sp = new URLSearchParams()
      if (next.length) sp.set('tech', next.join(','))
      setParams(sp)
      return next
    })
  }

  const filtered = useMemo(() => {
    if (!sel.length) return data
    return data.filter((p) => sel.every((t) => p.techStack.includes(t)))
  }, [data, sel])

  return (
    <>
      <Helmet>
        <title>Proyectos</title>
      </Helmet>
      <div className="mx-auto max-w-6xl px-4 py-16 sm:px-6">
        <h1 className="font-display text-4xl font-bold">Proyectos</h1>
        <div className="mt-6 flex flex-wrap gap-2">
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
        <div className="mt-10 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {filtered.map((p) => (
            <motion.article key={p.id} layout whileHover={{ y: -4 }} className="overflow-hidden rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)]">
              <Link to={`/projects/${p.slug}`}>
                {p.imageUrl ? <img src={p.imageUrl} alt={p.title} width={640} height={360} className="h-40 w-full object-cover" loading="lazy" /> : <div className="h-40 bg-slate-800/40" />}
                <div className="p-4">
                  <h2 className="font-semibold">{p.title}</h2>
                  <p className="mt-2 line-clamp-3 text-sm text-[var(--color-text-secondary)]">{p.description}</p>
                </div>
              </Link>
            </motion.article>
          ))}
        </div>
      </div>
    </>
  )
}
