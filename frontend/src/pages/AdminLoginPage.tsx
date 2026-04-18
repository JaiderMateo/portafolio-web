import { useState } from 'react'
import { Helmet } from 'react-helmet-async'
import { useNavigate } from 'react-router-dom'
import { api, setAccessToken } from '../services/api'

export function AdminLoginPage() {
  const nav = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [err, setErr] = useState<string | null>(null)

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    setErr(null)
    try {
      const { data } = await api.post<{ accessToken: string }>('/auth/login', { email, password })
      setAccessToken(data.accessToken)
      nav('/admin')
    } catch {
      setErr('Credenciales inválidas')
    }
  }

  return (
    <>
      <Helmet>
        <title>Admin — Login</title>
        <meta name="robots" content="noindex,nofollow" />
      </Helmet>
      <div className="mx-auto flex min-h-[70vh] max-w-md flex-col justify-center px-4">
        <h1 className="font-display text-2xl font-bold">Admin</h1>
        <form onSubmit={submit} className="mt-6 space-y-4 rounded-2xl border border-[var(--color-border)] bg-[var(--color-bg-card)] p-6">
          <div>
            <label htmlFor="adm-email" className="text-sm">
              Email
            </label>
            <input id="adm-email" type="email" value={email} onChange={(e) => setEmail(e.target.value)} className="mt-1 w-full rounded-lg border border-[var(--color-border)] bg-transparent px-3 py-2" required />
          </div>
          <div>
            <label htmlFor="adm-pass" className="text-sm">
              Password
            </label>
            <input id="adm-pass" type="password" value={password} onChange={(e) => setPassword(e.target.value)} className="mt-1 w-full rounded-lg border border-[var(--color-border)] bg-transparent px-3 py-2" required />
          </div>
          {err ? <p className="text-sm text-red-600">{err}</p> : null}
          <button type="submit" className="w-full rounded-xl bg-[var(--color-accent)] py-2 text-sm font-semibold text-white">
            Entrar
          </button>
        </form>
      </div>
    </>
  )
}
