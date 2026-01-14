import React, { useMemo, useState } from 'react'

function formatDate(dateString) {
  if (!dateString) return ''
  const d = new Date(dateString)
  if (Number.isNaN(d.getTime())) return ''
  return d.toISOString().slice(0, 10)
}

export default function NewsList() {
  const [news, setNews] = useState([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  // Simple "form" to fetch either list or single item
  const [id, setId] = useState('')

  const endpoint = useMemo(() => {
    const trimmed = id.trim()
    if (!trimmed) return '/api/news'
    return `/api/news/${encodeURIComponent(trimmed)}`
  }, [id])

  async function onSubmit(e) {
    e.preventDefault()

    setLoading(true)
    setError('')

    try {
      const res = await fetch(endpoint)
      if (!res.ok) {
        throw new Error(`Request failed: ${res.status}`)
      }

      const data = await res.json()
      const items = Array.isArray(data) ? data : [data]
      setNews(items)
    } catch (err) {
      setNews([])
      setError(err?.message ?? 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="container">
      <p className="hint">
        Fetch news from <code>/api/news</code>.
      </p>

      <form className="form" onSubmit={onSubmit}>
        <label>
          News Id (optional)
          <input
            value={id}
            onChange={(e) => setId(e.target.value)}
            placeholder="e.g. 1234"
          />
        </label>
        <button type="submit" disabled={loading}>
          {loading ? 'Loading…' : 'Fetch'}
        </button>
      </form>

      {error ? <div className="error">{error}</div> : null}

      <ul className="list">
        {news.map((n) => (
          <li key={n.id} className="card">
            <div className="title">{n.title}</div>
            <div className="meta">{formatDate(n.publishDate)}</div>
            {n.summary ? <div className="summary">{n.summary}</div> : null}
          </li>
        ))}
      </ul>

      {!loading && !error && news.length === 0 ? (
        <div className="empty">No data loaded yet.</div>
      ) : null}
    </div>
  )
}
