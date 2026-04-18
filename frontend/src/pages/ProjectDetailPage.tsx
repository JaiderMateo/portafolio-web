import { useQuery } from '@tanstack/react-query'
import { Helmet } from 'react-helmet-async'
import { Link, useParams } from 'react-router-dom'
import { api } from '../services/api'
import type { Project } from '../types/api'

export function ProjectDetailPage() {
  const { slug } = useParams()
  const { data } = useQuery({
    queryKey: ['project', slug],
    queryFn: async () => (await api.get<Project>(`/projects/${slug}`)).data,
    enabled: !!slug,
  })

  if (!data) {
    return (
      <div className="p-16 text-center text-[var(--color-text-secondary)]">
        Cargando…
      </div>
    )
  }

  return (
    <>
      <Helmet>
        <title>{data.title}</title>
        <meta name="description" content={data.description} />
      </Helmet>
      <article className="mx-auto max-w-3xl px-4 py-16 sm:px-6">
        <Link to="/projects" className="text-sm text-[var(--color-accent)]">
          ← Volver
        </Link>
        <h1 className="mt-4 font-display text-4xl font-bold">{data.title}</h1>
        <div className="mt-4 flex flex-wrap gap-2">
          {data.techStack.map((x) => (
            <span key={x} className="rounded-full bg-[var(--color-bg-secondary)] px-3 py-1 text-xs">
              {x}
            </span>
          ))}
        </div>
        {data.imageUrl ? (
          <img src={data.imageUrl} alt={data.title} width={960} height={540} className="mt-8 w-full rounded-2xl object-cover" loading="lazy" />
        ) : null}
        <div className="prose prose-invert mt-8 max-w-none text-[var(--color-text-secondary)]">
          <p className="whitespace-pre-line">{data.longDescription}</p>
        </div>
        <div className="mt-8 flex gap-4">
          {data.demoUrl ? (
            <a href={data.demoUrl} className="rounded-xl bg-[var(--color-accent)] px-4 py-2 text-sm font-semibold text-white" rel="noreferrer" target="_blank">
              Demo
            </a>
          ) : null}
          {data.githubUrl ? (
            <a href={data.githubUrl} className="rounded-xl border border-[var(--color-border)] px-4 py-2 text-sm" rel="noreferrer" target="_blank">
              GitHub
            </a>
          ) : null}
        </div>
      </article>
    </>
  )
}
