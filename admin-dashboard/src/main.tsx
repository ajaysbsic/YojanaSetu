import React, { useMemo, useState } from 'react'
import { createRoot } from 'react-dom/client'

type HealthResponse = {
  totalSchemes: number
  pendingApprovals: number
  crawlFailures: Array<{ source: string; lastSyncedAt: string; reason: string }>
  sources: Array<{ source: string; lastSyncedAt: string; recordCount: number; pendingApprovals: number }>
}

type PendingApproval = {
  sourceRecordId: string
  source: string
  sourceUrl: string
  rawCategory: string | null
  rawState: string | null
  rawMinistry: string | null
  lastSyncedAt: string
  scheme: {
    schemeId: string
    nameEnglish: string
    category: string
    state: string
    ministry: string
  }
}

type SchemeUpsert = {
  nameEnglish: string
  nameHindi: string
  descriptionEnglish: string
  descriptionHindi: string
  benefitsEnglish: string
  benefitsHindi: string
  eligibilityEnglish: string
  eligibilityHindi: string
  ministry: string
  minAge: number
  maxAge: number
  minIncome: number
  maxIncome: number
  gender: string
  category: string
  isFarmer: boolean
  isStudent: boolean
  isDisabled: boolean
  isBusinessOwner: boolean
  state: string
  applyUrl: string
}

const defaultScheme: SchemeUpsert = {
  nameEnglish: '',
  nameHindi: '',
  descriptionEnglish: '',
  descriptionHindi: '',
  benefitsEnglish: '',
  benefitsHindi: '',
  eligibilityEnglish: '',
  eligibilityHindi: '',
  ministry: 'Unknown',
  minAge: 0,
  maxAge: 120,
  minIncome: 0,
  maxIncome: 999999999,
  gender: 'Any',
  category: 'All',
  isFarmer: false,
  isStudent: false,
  isDisabled: false,
  isBusinessOwner: false,
  state: 'All',
  applyUrl: ''
}

function App() {
  const [baseUrl, setBaseUrl] = useState('http://localhost:5091')
  const [adminUserId, setAdminUserId] = useState('')
  const [status, setStatus] = useState('')
  const [health, setHealth] = useState<HealthResponse | null>(null)
  const [pending, setPending] = useState<PendingApproval[]>([])
  const [createForm, setCreateForm] = useState<SchemeUpsert>(defaultScheme)
  const [editSchemeId, setEditSchemeId] = useState('')
  const [editForm, setEditForm] = useState<SchemeUpsert>(defaultScheme)
  const [approveSchemeId, setApproveSchemeId] = useState('')
  const [correctSourceRecordId, setCorrectSourceRecordId] = useState('')
  const [correctRawCategory, setCorrectRawCategory] = useState('')
  const [correctRawState, setCorrectRawState] = useState('')
  const [correctRawMinistry, setCorrectRawMinistry] = useState('')

  const headers = useMemo(
    () => ({
      'Content-Type': 'application/json',
      'x-admin-user-id': adminUserId
    }),
    [adminUserId]
  )

  async function call(path: string, init?: RequestInit) {
    const response = await fetch(`${baseUrl}${path}`, {
      ...init,
      headers: {
        ...headers,
        ...(init?.headers ?? {})
      }
    })

    if (!response.ok) {
      const text = await response.text()
      throw new Error(text || `HTTP ${response.status}`)
    }

    if (response.status === 204) {
      return null
    }

    return response.json()
  }

  async function loadHealth() {
    try {
      const data = await call('/api/admin/health')
      setHealth(data)
      setStatus('Loaded ingestion health successfully.')
    } catch (error) {
      setStatus(`Health load failed: ${(error as Error).message}`)
    }
  }

  async function loadPending() {
    try {
      const data = await call('/api/admin/pending-approvals?take=100')
      setPending(data)
      setStatus('Loaded pending approvals successfully.')
    } catch (error) {
      setStatus(`Pending approvals load failed: ${(error as Error).message}`)
    }
  }

  async function createScheme() {
    try {
      await call('/api/admin/schemes', {
        method: 'POST',
        body: JSON.stringify(createForm)
      })
      setStatus('Manual scheme created successfully.')
    } catch (error) {
      setStatus(`Create scheme failed: ${(error as Error).message}`)
    }
  }

  async function updateScheme() {
    try {
      await call(`/api/admin/schemes/${editSchemeId}`, {
        method: 'PUT',
        body: JSON.stringify(editForm)
      })
      setStatus('Scheme updated successfully.')
    } catch (error) {
      setStatus(`Update scheme failed: ${(error as Error).message}`)
    }
  }

  async function approveScheme() {
    try {
      await call(`/api/admin/schemes/${approveSchemeId}/approve`, {
        method: 'POST',
        body: JSON.stringify({ verifyAllSources: true })
      })
      setStatus('Scheme approved successfully.')
      await loadPending()
    } catch (error) {
      setStatus(`Approve scheme failed: ${(error as Error).message}`)
    }
  }

  async function correctSource() {
    try {
      await call(`/api/admin/source-records/${correctSourceRecordId}/correct`, {
        method: 'PUT',
        body: JSON.stringify({
          rawCategory: correctRawCategory,
          rawState: correctRawState,
          rawMinistry: correctRawMinistry,
          isVerified: true
        })
      })
      setStatus('Source parser correction applied successfully.')
      await loadPending()
    } catch (error) {
      setStatus(`Parser correction failed: ${(error as Error).message}`)
    }
  }

  return (
    <div style={{ fontFamily: 'Segoe UI, sans-serif', margin: '24px auto', maxWidth: 1200, padding: '0 16px' }}>
      <h1>YojanaSetu Admin Dashboard</h1>

      <div style={{ display: 'grid', gridTemplateColumns: '2fr 2fr 1fr', gap: 8, marginBottom: 12 }}>
        <input value={baseUrl} onChange={e => setBaseUrl(e.target.value)} placeholder="API Base URL" />
        <input value={adminUserId} onChange={e => setAdminUserId(e.target.value)} placeholder="Admin User Id" />
        <button onClick={loadHealth}>Load Health</button>
      </div>

      <p>{status}</p>

      <section style={{ border: '1px solid #ddd', padding: 12, marginBottom: 12 }}>
        <h2>Ingestion Health</h2>
        <button onClick={loadHealth}>Refresh Health</button>
        {health && (
          <div>
            <p>Total schemes: {health.totalSchemes}</p>
            <p>Pending approvals: {health.pendingApprovals}</p>
            <h3>Crawl Failures</h3>
            <ul>
              {health.crawlFailures.map(item => (
                <li key={`${item.source}-${item.lastSyncedAt}`}>{item.source} | {item.lastSyncedAt} | {item.reason}</li>
              ))}
            </ul>
          </div>
        )}
      </section>

      <section style={{ border: '1px solid #ddd', padding: 12, marginBottom: 12 }}>
        <h2>Pending Approvals</h2>
        <button onClick={loadPending}>Load Pending Approvals</button>
        <ul>
          {pending.slice(0, 20).map(item => (
            <li key={item.sourceRecordId}>
              {item.scheme.nameEnglish} | {item.source} | {item.rawCategory ?? '-'} | record: {item.sourceRecordId}
            </li>
          ))}
        </ul>
      </section>

      <section style={{ border: '1px solid #ddd', padding: 12, marginBottom: 12 }}>
        <h2>Manual Scheme Add</h2>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 8 }}>
          <input value={createForm.nameEnglish} onChange={e => setCreateForm({ ...createForm, nameEnglish: e.target.value })} placeholder="Name English" />
          <input value={createForm.category} onChange={e => setCreateForm({ ...createForm, category: e.target.value })} placeholder="Category" />
          <input value={createForm.state} onChange={e => setCreateForm({ ...createForm, state: e.target.value })} placeholder="State" />
          <input value={createForm.ministry} onChange={e => setCreateForm({ ...createForm, ministry: e.target.value })} placeholder="Ministry" />
          <input value={createForm.applyUrl} onChange={e => setCreateForm({ ...createForm, applyUrl: e.target.value })} placeholder="Apply URL" />
          <input value={createForm.descriptionEnglish} onChange={e => setCreateForm({ ...createForm, descriptionEnglish: e.target.value })} placeholder="Description" />
        </div>
        <button onClick={createScheme} style={{ marginTop: 8 }}>Create Scheme</button>
      </section>

      <section style={{ border: '1px solid #ddd', padding: 12, marginBottom: 12 }}>
        <h2>Edit Scheme</h2>
        <input value={editSchemeId} onChange={e => setEditSchemeId(e.target.value)} placeholder="Scheme Id" style={{ width: '100%', marginBottom: 8 }} />
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 8 }}>
          <input value={editForm.nameEnglish} onChange={e => setEditForm({ ...editForm, nameEnglish: e.target.value })} placeholder="Name English" />
          <input value={editForm.category} onChange={e => setEditForm({ ...editForm, category: e.target.value })} placeholder="Category" />
          <input value={editForm.state} onChange={e => setEditForm({ ...editForm, state: e.target.value })} placeholder="State" />
          <input value={editForm.ministry} onChange={e => setEditForm({ ...editForm, ministry: e.target.value })} placeholder="Ministry" />
          <input value={editForm.applyUrl} onChange={e => setEditForm({ ...editForm, applyUrl: e.target.value })} placeholder="Apply URL" />
          <input value={editForm.descriptionEnglish} onChange={e => setEditForm({ ...editForm, descriptionEnglish: e.target.value })} placeholder="Description" />
        </div>
        <button onClick={updateScheme} style={{ marginTop: 8 }}>Update Scheme</button>
      </section>

      <section style={{ border: '1px solid #ddd', padding: 12, marginBottom: 12 }}>
        <h2>Approve Scheme</h2>
        <input value={approveSchemeId} onChange={e => setApproveSchemeId(e.target.value)} placeholder="Scheme Id" style={{ width: '100%', marginBottom: 8 }} />
        <button onClick={approveScheme}>Approve</button>
      </section>

      <section style={{ border: '1px solid #ddd', padding: 12 }}>
        <h2>Parser Correction</h2>
        <input value={correctSourceRecordId} onChange={e => setCorrectSourceRecordId(e.target.value)} placeholder="Source Record Id" style={{ width: '100%', marginBottom: 8 }} />
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 8 }}>
          <input value={correctRawCategory} onChange={e => setCorrectRawCategory(e.target.value)} placeholder="Raw Category" />
          <input value={correctRawState} onChange={e => setCorrectRawState(e.target.value)} placeholder="Raw State" />
          <input value={correctRawMinistry} onChange={e => setCorrectRawMinistry(e.target.value)} placeholder="Raw Ministry" />
        </div>
        <button onClick={correctSource} style={{ marginTop: 8 }}>Apply Correction + Verify</button>
      </section>
    </div>
  )
}

createRoot(document.getElementById('root')!).render(<App />)