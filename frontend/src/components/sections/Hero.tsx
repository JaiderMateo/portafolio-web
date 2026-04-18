import { getGPUTier } from 'detect-gpu'
import { motion } from 'framer-motion'
import { lazy, Suspense, useEffect, useState } from 'react'
import { useTranslation } from 'react-i18next'
import { useReducedMotion } from '../../hooks/useReducedMotion'

const HeroScene = lazy(() => import('./HeroScene').then((m) => ({ default: m.HeroScene })))

const roles = ['Full Stack Developer', '.NET Architect', 'React Engineer']

export function Hero() {
  const { t } = useTranslation()
  const reduce = useReducedMotion()
  const [use3d, setUse3d] = useState(false)
  const [roleIdx, setRoleIdx] = useState(0)

  useEffect(() => {
    let cancelled = false
    void getGPUTier().then((tier) => {
      const n = typeof tier === 'object' && tier && 'tier' in tier ? Number((tier as { tier?: number }).tier) : 0
      if (!cancelled && n >= 2) setUse3d(true)
    })
    return () => {
      cancelled = true
    }
  }, [])

  useEffect(() => {
    if (reduce) return
    const id = window.setInterval(() => setRoleIdx((i) => (i + 1) % roles.length), 2800)
    return () => window.clearInterval(id)
  }, [reduce])

  const name = 'Alex Developer'
  const letters = name.split('')

  return (
    <section className="relative min-h-[90vh] overflow-hidden" aria-labelledby="hero-title">
      <div className="absolute inset-0 -z-10">
        {use3d && !reduce ? (
          <Suspense fallback={<div className="h-full w-full bg-gradient-to-br from-slate-900 via-indigo-950 to-slate-900" />}>
            <div className="h-full w-full">
              <HeroScene />
            </div>
          </Suspense>
        ) : (
          <div className="h-full w-full animate-pulse bg-gradient-to-br from-slate-900 via-indigo-900/80 to-slate-900" />
        )}
      </div>
      <div className="relative mx-auto flex max-w-6xl flex-col justify-center px-4 pb-24 pt-28 sm:px-6">
        <h1 id="hero-title" className="font-display text-4xl font-bold leading-tight text-white sm:text-6xl">
          {letters.map((ch, i) => (
            <motion.span
              key={`${ch}-${i}`}
              initial={reduce ? false : { opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: i * 0.05, duration: 0.4 }}
              className="inline-block"
            >
              {ch === ' ' ? '\u00A0' : ch}
            </motion.span>
          ))}
        </h1>
        <p className="mt-4 max-w-2xl text-lg text-indigo-100/90" aria-live="polite">
          {reduce ? roles[0] : roles[roleIdx]}
        </p>
        <p className="mt-3 max-w-xl text-sm text-slate-200/80">
          Arquitectura limpia, productos rápidos y experiencias memorables. Especializado en React, .NET y plataformas cloud.
        </p>
        <motion.div
          className="mt-10 flex flex-wrap gap-3"
          initial={reduce ? false : { opacity: 0, y: 16 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 1, duration: 0.5 }}
        >
          <a
            href="#projects"
            className="rounded-xl bg-[var(--color-accent)] px-5 py-3 text-sm font-semibold text-white shadow-lg shadow-indigo-500/30"
          >
            {t('hero.cta.projects')}
          </a>
          <a
            href="#contact"
            className="rounded-xl border border-white/30 px-5 py-3 text-sm font-semibold text-white backdrop-blur"
          >
            {t('hero.cta.contact')}
          </a>
        </motion.div>
        <motion.div
          className="absolute bottom-8 left-1/2 -translate-x-1/2 text-white/70"
          animate={reduce ? undefined : { y: [0, 6, 0] }}
          transition={{ repeat: Infinity, duration: 2 }}
          aria-hidden="true"
        >
          {t('hero.scroll')} v
        </motion.div>
      </div>
    </section>
  )
}
