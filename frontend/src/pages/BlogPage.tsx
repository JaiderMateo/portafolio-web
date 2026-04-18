import { useInfiniteQuery } from '@tanstack/react-query'
import { Helmet } from 'react-helmet-async'
import { Link, useSearchParams } from 'react-router-dom'
import { api } from '../services/api'
import type { BlogPostList } from '../types/api'

type Page = { items: BlogPostList[]; total: number }

export function BlogPage() {
  const [params] = useSearchParams()
  const tag = params.get('tag') || undefined

  const q = useInfiniteQuery({
    queryKey: ['blog', tag],
    initialPageParam: 1,
    queryFn: async ({ pageParam }) =>
      (await api.get<Page>('/blog', { params: { page: pageParam, limit: 9, tag } })).data,
    getNextPageParam: (last, pages) => {
      const loaded = pages.reduce((n, p) => n + p.items.length, 0)
      return loaded < last.total ? pages.length + 1 : undefined
    },
  })

  const items = q.data?.pages.flatMap((p) => p.items) ?? []

  return (
    <>
      <Helmet>
        <title>Blog</title>
      </Helmet>
      <div className="mx-auto max-w-5xl px-4 py-16 sm:px-6">
        <h1 className="font-display text-4xl font-bold">Blog</h1>
        <div className="mt-10 grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          {items.map((b) => (
            <article key={b.id} className="overflow-hidden rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)]">
              <Link to={`/blog/${b.slug}`}>
                {b.coverImageUrl ? (
                  <img src={b.coverImageUrl} alt="" width={640} height={360} className="h-40 w-full object-cover" loading="lazy" />
                ) : (
                  <div className="h-40 bg-gradient-to-br from-indigo-500/20 to-slate-800/30" />
                )}
                <div className="p-4">
                  <h2 className="font-semibold leading-snug">{b.title}</h2>
                  <p className="mt-2 line-clamp-3 text-sm text-[var(--color-text-secondary)]">{b.excerpt}</p>
                  <p className="mt-2 text-xs text-[var(--color-text-secondary)]">
                    {b.readingTimeMin} min · {b.publishedAt?.slice(0, 10)}
                  </p>
                </div>
              </Link>
            </article>
          ))}
        </div>
        {q.hasNextPage ? (
          <button type="button" className="mt-10 w-full rounded-xl border border-[var(--color-border)] py-3 text-sm" onClick={() => void q.fetchNextPage()} disabled={q.isFetchingNextPage}>
            {q.isFetchingNextPage ? '…' : 'Cargar más'}
          </button>
        ) : null}
      </div>
    </>
  )
}
