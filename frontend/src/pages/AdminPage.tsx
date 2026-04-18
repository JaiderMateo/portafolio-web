import { useQuery } from '@tanstack/react-query'
import { Helmet } from 'react-helmet-async'
import { Link } from 'react-router-dom'
import { api } from '../services/api'

type Dash = { projects: number; posts: number; unreadMessages: number }

export function AdminPage() {
  const { data } = useQuery({
    queryKey: ['admin-dash'],
    queryFn: async () => (await api.get<Dash>('/admin/dashboard')).data,
  })

  return (
    <>
      <Helmet>
        <title>Admin</title>
        <meta name="robots" content="noindex,nofollow" />
      </Helmet>
      <div className="mx-auto max-w-4xl px-4 py-12 sm:px-6" role="main">
        <div className="flex items-center justify-between gap-4">
          <h1 className="font-display text-2xl font-bold">Panel</h1>
          <Link to="/" className="text-sm text-[var(--color-accent)]">
            Sitio
          </Link>
        </div>
        <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
          Gestiona contenido vía API. Este panel muestra métricas; el CRUD completo puede ampliarse con formularios enlazados a los endpoints <code className="rounded bg-[var(--color-bg-secondary)] px-1">/api/v1/admin/*</code>.
        </p>
        <div className="mt-8 grid gap-4 sm:grid-cols-3">
          <div className="rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-5">
            <div className="text-3xl font-bold text-[var(--color-accent)]">{data?.projects ?? '—'}</div>
            <div className="text-sm text-[var(--color-text-secondary)]">Proyectos</div>
          </div>
          <div className="rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-5">
            <div className="text-3xl font-bold text-[var(--color-accent)]">{data?.posts ?? '—'}</div>
            <div className="text-sm text-[var(--color-text-secondary)]">Posts</div>
          </div>
          <div className="rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-5">
            <div className="text-3xl font-bold text-[var(--color-accent)]">{data?.unreadMessages ?? '—'}</div>
            <div className="text-sm text-[var(--color-text-secondary)]">Mensajes sin leer</div>
          </div>
        </div>
      </div>
    </>
  )
}
