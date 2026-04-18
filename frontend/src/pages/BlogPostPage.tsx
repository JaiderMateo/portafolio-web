import { useQuery } from '@tanstack/react-query'
import 'highlight.js/styles/github-dark.css'
import Markdown from 'react-markdown'
import { Helmet } from 'react-helmet-async'
import { Link, useParams } from 'react-router-dom'
import rehypeHighlight from 'rehype-highlight'
import { api } from '../services/api'
import type { BlogPostDetail } from '../types/api'

const blogLd = (post: BlogPostDetail, url: string) => ({
  '@context': 'https://schema.org',
  '@type': 'BlogPosting',
  headline: post.title,
  datePublished: post.publishedAt,
  dateModified: post.updatedAt,
  image: post.coverImageUrl,
  url,
})

export function BlogPostPage() {
  const { slug } = useParams()
  const { data } = useQuery({
    queryKey: ['blog-post', slug],
    queryFn: async () => (await api.get<BlogPostDetail>(`/blog/${slug}`)).data,
    enabled: !!slug,
  })

  if (!data) {
    return <div className="p-16 text-center">Cargando…</div>
  }

  const origin = typeof window !== 'undefined' ? window.location.origin : ''
  const url = `${origin}/blog/${data.slug}`

  return (
    <>
      <Helmet>
        <title>{data.title}</title>
        <meta name="description" content={data.excerpt} />
        {data.coverImageUrl ? <meta property="og:image" content={data.coverImageUrl} /> : null}
        <script type="application/ld+json">{JSON.stringify(blogLd(data, url))}</script>
      </Helmet>
      <article className="mx-auto max-w-3xl px-4 py-16 sm:px-6">
        <Link to="/blog" className="text-sm text-[var(--color-accent)]">
          ← Blog
        </Link>
        <h1 className="mt-4 font-display text-4xl font-bold">{data.title}</h1>
        <p className="mt-2 text-sm text-[var(--color-text-secondary)]">
          {data.readingTimeMin} min · {data.publishedAt?.slice(0, 10)}
        </p>
        <div className="mt-4 flex flex-wrap gap-2">
          {data.tags.map((t) => (
            <span key={t} className="rounded-full bg-[var(--color-bg-secondary)] px-3 py-1 text-xs">
              {t}
            </span>
          ))}
        </div>
        {data.coverImageUrl ? (
          <img src={data.coverImageUrl} alt="" width={960} height={540} className="mt-8 w-full rounded-2xl object-cover" loading="lazy" />
        ) : null}
        <div className="prose prose-invert mt-10 max-w-none font-mono text-sm">
          <Markdown rehypePlugins={[rehypeHighlight]}>{data.content}</Markdown>
        </div>
      </article>
    </>
  )
}
