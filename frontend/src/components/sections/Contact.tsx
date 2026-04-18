import { zodResolver } from '@hookform/resolvers/zod'
import { motion } from 'framer-motion'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import { z } from 'zod'
import { api } from '../../services/api'
import { FadeIn } from '../ui/Animation'

const schema = z.object({
  name: z.string().min(2).max(200),
  email: z.string().email(),
  subject: z.string().min(2).max(300),
  message: z.string().min(10).max(10000),
  website: z.string().optional(),
})

type Form = z.infer<typeof schema>

export function Contact() {
  const { t } = useTranslation()
  const [status, setStatus] = useState<'idle' | 'ok' | 'err'>('idle')
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Form>({ resolver: zodResolver(schema) })

  const onSubmit = async (v: Form) => {
    setStatus('idle')
    try {
      await api.post('/contact', {
        name: v.name,
        email: v.email,
        subject: v.subject,
        message: v.message,
        honeypot: v.website,
      })
      setStatus('ok')
    } catch {
      setStatus('err')
    }
  }

  return (
    <section id="contact" className="py-20">
      <div className="mx-auto grid max-w-6xl gap-10 px-4 sm:grid-cols-2 sm:px-6">
        <FadeIn>
          <h2 className="font-display text-3xl font-bold">{t('contact.title')}</h2>
          <p className="mt-3 text-[var(--color-text-secondary)]">
            ¿Un proyecto, una idea o una colaboración? Escríbeme.
          </p>
          <ul className="mt-6 space-y-2 text-sm">
            <li>
              <a className="text-[var(--color-accent)]" href="https://github.com">
                GitHub
              </a>
            </li>
            <li>
              <a className="text-[var(--color-accent)]" href="https://linkedin.com">
                LinkedIn
              </a>
            </li>
          </ul>
        </FadeIn>
        <FadeIn delay={0.05}>
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4 rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-6" noValidate>
            <input type="text" tabIndex={-1} autoComplete="off" className="hidden" aria-hidden {...register('website')} />
            <div>
              <label htmlFor="name" className="text-sm font-medium">
                Nombre
              </label>
              <input id="name" className="mt-1 w-full rounded-lg border border-[var(--color-border)] bg-transparent px-3 py-2" {...register('name')} aria-invalid={!!errors.name} aria-describedby={errors.name ? 'name-err' : undefined} />
              {errors.name ? (
                <p id="name-err" className="mt-1 text-xs text-red-500">
                  {errors.name.message}
                </p>
              ) : null}
            </div>
            <div>
              <label htmlFor="email" className="text-sm font-medium">
                Email
              </label>
              <input id="email" type="email" className="mt-1 w-full rounded-lg border border-[var(--color-border)] bg-transparent px-3 py-2" {...register('email')} aria-invalid={!!errors.email} aria-describedby={errors.email ? 'email-err' : undefined} />
              {errors.email ? (
                <p id="email-err" className="mt-1 text-xs text-red-500">
                  {errors.email.message}
                </p>
              ) : null}
            </div>
            <div>
              <label htmlFor="subject" className="text-sm font-medium">
                Asunto
              </label>
              <input id="subject" className="mt-1 w-full rounded-lg border border-[var(--color-border)] bg-transparent px-3 py-2" {...register('subject')} />
            </div>
            <div>
              <label htmlFor="message" className="text-sm font-medium">
                Mensaje
              </label>
              <textarea id="message" rows={4} className="mt-1 w-full rounded-lg border border-[var(--color-border)] bg-transparent px-3 py-2" {...register('message')} />
            </div>
            <motion.button
              type="submit"
              disabled={isSubmitting}
              whileTap={{ scale: 0.98 }}
              className="w-full rounded-xl bg-[var(--color-accent)] py-3 text-sm font-semibold text-white disabled:opacity-60"
            >
              {isSubmitting ? '…' : t('contact.send')}
            </motion.button>
            {status === 'ok' ? <p className="text-sm text-emerald-600">{t('contact.success')}</p> : null}
            {status === 'err' ? <p className="text-sm text-red-600">{t('contact.error')}</p> : null}
          </form>
        </FadeIn>
      </div>
    </section>
  )
}
