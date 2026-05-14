import { useCallback, useEffect, useMemo, useState } from 'react'
import './App.css'

type Language = 'pl' | 'en'
type DeviceOnlineStatus = 'Offline' | 'Online'
type DeviceChargeStatus = 'NotCharging' | 'Charging'
type DeviceNetworkType = '1' | '2' | 'Wifi' | 'Cellular'
type DeviceStatus =
  | 'StandBy'
  | 'Standby'
  | 'Working'
  | 'Paused'
  | 'Mapping'
  | 'Updating'
  | 'Offline'
  | 'Returning'
  | 'Abnormal'

type ApiEnvelope<T> = {
  code: number
  msg: string
  msgTitle: string | null
  data: T | null
  requestId: string
}

type DeviceInfo = {
  id: string
  name: string | null
  nickname: string | null
  model: string | null
  icon: string | null
  online: DeviceOnlineStatus | number
}

type DeviceDetail = DeviceInfo & {
  version: string | null
  status: DeviceStatus | string | null
  batteryLevel: number | null
  chargeStatus: DeviceChargeStatus | number
  network: {
    usedNetwork: DeviceNetworkType
    wifiAvailable: boolean
    wifiRssi: number
    cellularAvailable: boolean
    cellularRssi: number
  } | null
}

type WorkTask = {
  taskId: string
  taskName: string
}

type WorkAction = 'START' | 'PAUSE' | 'RESUME' | 'STOP' | 'RETURN' | 'CANCEL_RETURN'

type WorkActionResponse = {
  commandResult: boolean
  resultMessage: string
}

const copy = {
  pl: {
    title: 'Centrum sterowania Mammotion',
    subtitle: 'Panel pracy kosiarki, telemetria i komendy w jednym miejscu.',
    refresh: 'Odśwież',
    requestFailed: 'Błąd zapytania',
    actionAccepted: 'Komenda przyjęta',
    fleet: 'Flota',
    mowers: 'Kosiarki',
    loadingDevices: 'Ładowanie kosiarek...',
    noMowers: 'API nie zwróciło żadnej kosiarki.',
    unknownModel: 'Nieznany model',
    selectedDevice: 'Wybrane urządzenie',
    noMowerSelected: 'Nie wybrano kosiarki',
    loadDevices: 'Wczytaj urządzenia, aby rozpocząć.',
    battery: 'Bateria',
    status: 'Status',
    network: 'Sieć',
    telemetry: 'Telemetria',
    deviceDetails: 'Szczegóły urządzenia',
    syncing: 'Synchronizacja',
    name: 'Nazwa',
    model: 'Model',
    version: 'Wersja',
    online: 'Połączenie',
    charge: 'Ładowanie',
    wifiRssi: 'Wi-Fi RSSI',
    cellularRssi: '4G RSSI',
    source: 'Źródło',
    liveApi: 'Live API',
    selectMower: 'Wybierz kosiarkę, aby zobaczyć status na żywo.',
    command: 'Komenda',
    workAction: 'Akcja pracy',
    action: 'Akcja',
    task: 'Zadanie',
    noPlans: 'Brak dostępnych planów',
    sendCommand: 'Wyślij komendę',
    plan: 'Plan',
    availableTasks: 'Dostępne zadania',
    noTasks: 'Brak zadań pracy dla tej kosiarki.',
    onlineValue: 'Online',
    offlineValue: 'Offline',
    charging: 'Ładuje',
    notCharging: 'Nie ładuje',
    statusValue: 'Status',
    language: 'Język',
  },
  en: {
    title: 'Mammotion Control Center',
    subtitle: 'Mower operations, telemetry, and commands in one focused workspace.',
    refresh: 'Refresh',
    requestFailed: 'Request failed',
    actionAccepted: 'Action accepted',
    fleet: 'Fleet',
    mowers: 'Mowers',
    loadingDevices: 'Loading devices...',
    noMowers: 'No mowers returned by API.',
    unknownModel: 'Unknown model',
    selectedDevice: 'Selected device',
    noMowerSelected: 'No mower selected',
    loadDevices: 'Load devices to begin.',
    battery: 'Battery',
    status: 'Status',
    network: 'Network',
    telemetry: 'Telemetry',
    deviceDetails: 'Device details',
    syncing: 'Syncing',
    name: 'Name',
    model: 'Model',
    version: 'Version',
    online: 'Connection',
    charge: 'Charge',
    wifiRssi: 'Wi-Fi RSSI',
    cellularRssi: '4G RSSI',
    source: 'Source',
    liveApi: 'Live API',
    selectMower: 'Select a mower to inspect live status.',
    command: 'Command',
    workAction: 'Work action',
    action: 'Action',
    task: 'Task',
    noPlans: 'No plans available',
    sendCommand: 'Send command',
    plan: 'Plan',
    availableTasks: 'Available tasks',
    noTasks: 'No work tasks returned for this mower.',
    onlineValue: 'Online',
    offlineValue: 'Offline',
    charging: 'Charging',
    notCharging: 'Not charging',
    statusValue: 'Status',
    language: 'Language',
  },
} satisfies Record<Language, Record<string, string>>

const actionCopy = {
  pl: [
    { value: 'START', label: 'Start', description: 'Rozpocznij koszenie od razu. Kosiarka przejdzie do pracy.' },
    { value: 'PAUSE', label: 'Pauza', description: 'Wstrzymaj aktualne koszenie. Możesz je później wznowić.' },
    { value: 'RESUME', label: 'Wznów', description: 'Wznów koszenie z trybu pauzy.' },
    { value: 'STOP', label: 'Stop', description: 'Zatrzymaj kosiarkę i zakończ aktualne zadanie.' },
    { value: 'RETURN', label: 'Powrót', description: 'Wyślij kosiarkę do stacji ładowania.' },
    { value: 'CANCEL_RETURN', label: 'Anuluj powrót', description: 'Anuluj aktualny powrót do stacji.' },
  ],
  en: [
    { value: 'START', label: 'Start', description: 'Start mowing immediately. The mower will start working.' },
    { value: 'PAUSE', label: 'Pause', description: 'Pause the current mowing operation. Can be resumed later.' },
    { value: 'RESUME', label: 'Resume', description: 'Resume mowing from a paused state.' },
    { value: 'STOP', label: 'Stop', description: 'Stop the mower immediately and terminate the current task.' },
    { value: 'RETURN', label: 'Return', description: 'Return to the charging dock.' },
    { value: 'CANCEL_RETURN', label: 'Cancel return', description: 'Cancel the ongoing return-to-dock command.' },
  ],
} satisfies Record<Language, Array<{ value: WorkAction; label: string; description: string }>>

const statusTone: Record<string, string> = {
  StandBy: 'ready',
  Standby: 'ready',
  Working: 'working',
  Paused: 'paused',
  Mapping: 'working',
  Updating: 'paused',
  Offline: 'offline',
  Returning: 'working',
  Abnormal: 'alert',
}

const statusCopy: Record<Language, Record<string, string>> = {
  pl: {
    StandBy: 'Gotowa',
    Standby: 'Gotowa',
    Working: 'Pracuje',
    Paused: 'Pauza',
    Mapping: 'Mapowanie',
    Updating: 'Aktualizacja',
    Offline: 'Offline',
    Returning: 'Powrót',
    Abnormal: 'Problem',
  },
  en: {
    StandBy: 'Standby',
    Standby: 'Standby',
    Working: 'Working',
    Paused: 'Paused',
    Mapping: 'Mapping',
    Updating: 'Updating',
    Offline: 'Offline',
    Returning: 'Returning',
    Abnormal: 'Abnormal',
  },
}

function App() {
  const [language, setLanguage] = useState<Language>('pl')
  const [devices, setDevices] = useState<DeviceInfo[]>([])
  const [selectedId, setSelectedId] = useState('')
  const [detail, setDetail] = useState<DeviceDetail | null>(null)
  const [tasks, setTasks] = useState<WorkTask[]>([])
  const [selectedTaskName, setSelectedTaskName] = useState('')
  const [selectedAction, setSelectedAction] = useState<WorkAction>('RETURN')
  const [loading, setLoading] = useState(false)
  const [detailLoading, setDetailLoading] = useState(false)
  const [notice, setNotice] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)

  const t = copy[language]
  const actions = actionCopy[language]

  const selectedDevice = useMemo(
    () => devices.find((device) => device.id === selectedId) ?? null,
    [devices, selectedId],
  )

  const fetchDevices = useCallback(async () => {
    setLoading(true)
    setError(null)
    try {
      const response = await readApi<ApiEnvelope<DeviceInfo[]>>('/api/Mammotion/mowers')
      const nextDevices = asArray(response.data)
      setDevices(nextDevices)
      setSelectedId((current) => current || nextDevices[0]?.id || '')
    } catch (err) {
      setDevices([])
      setSelectedId('')
      setError(errorMessage(err))
    } finally {
      setLoading(false)
    }
  }, [])

  const fetchDeviceContext = useCallback(async (deviceId: string) => {
    if (!deviceId) {
      setDetail(null)
      setTasks([])
      return
    }

    setDetailLoading(true)
    setError(null)
    try {
      const detailResponse = await readApi<ApiEnvelope<DeviceDetail>>(
        `/api/Mammotion/mowers/${encodeURIComponent(deviceId)}`,
      )
      setDetail(detailResponse.data)
    } catch (err) {
      setDetail(null)
      setError(errorMessage(err))
    }

    try {
      const tasksResponse = await readApi<ApiEnvelope<WorkTask[]>>(
        `/api/Mammotion/mower/${encodeURIComponent(deviceId)}/plan`,
      )
      const nextTasks = asArray(tasksResponse.data)
      setTasks(nextTasks)
      setSelectedTaskName(nextTasks[0]?.taskName || '')
    } catch (err) {
      setTasks([])
      setError(errorMessage(err))
    } finally {
      setDetailLoading(false)
    }
  }, [])

  useEffect(() => {
    void fetchDevices()
  }, [fetchDevices])

  useEffect(() => {
    void fetchDeviceContext(selectedId)
  }, [fetchDeviceContext, selectedId])

  async function sendAction() {
    if (!selectedId) return

    setNotice(null)
    setError(null)
    try {
      const body = {
        deviceId: selectedId,
        action: selectedAction,
        params:
          selectedAction === 'START' && selectedTaskName
            ? { taskName: selectedTaskName }
            : undefined,
      }
      const response = await readApi<ApiEnvelope<WorkActionResponse>>('/api/Mammotion/mower/action', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      })
      setNotice(response.data?.resultMessage || response.msgTitle || response.msg)
      await fetchDeviceContext(selectedId)
    } catch (err) {
      setError(errorMessage(err))
    }
  }

  return (
    <main className="app-shell">
      <header className="topbar">
        <div>
          <span className="eyebrow">HelionPath</span>
          <h1>{t.title}</h1>
          <p>{t.subtitle}</p>
        </div>
        <div className="topbar-actions">
          <div className="language-toggle" aria-label={t.language}>
            <button className={language === 'pl' ? 'active' : ''} onClick={() => setLanguage('pl')}>
              PL
            </button>
            <button className={language === 'en' ? 'active' : ''} onClick={() => setLanguage('en')}>
              EN
            </button>
          </div>
          <button className="secondary-button" onClick={() => void fetchDevices()} disabled={loading}>
            {t.refresh}
          </button>
        </div>
      </header>

      {(error || notice) && (
        <section className={`system-banner ${error ? 'error' : 'success'}`}>
          <strong>{error ? t.requestFailed : t.actionAccepted}</strong>
          <span>{error || notice}</span>
        </section>
      )}

      <section className="layout-grid">
        <aside className="device-panel">
          <div className="panel-heading">
            <div>
              <span className="eyebrow">{t.fleet}</span>
              <h2>{t.mowers}</h2>
            </div>
            <span className="count-pill">{devices.length}</span>
          </div>

          <div className="device-list">
            {loading && <div className="empty-state">{t.loadingDevices}</div>}
            {!loading && devices.length === 0 && <div className="empty-state">{t.noMowers}</div>}
            {devices.map((device) => (
              <button
                key={device.id}
                className={`device-row ${device.id === selectedId ? 'selected' : ''}`}
                onClick={() => setSelectedId(device.id)}
              >
                <span className="device-avatar">{initials(device.nickname || device.name || device.id)}</span>
                <span>
                  <strong>{device.nickname || device.name || device.id}</strong>
                  <small>{device.model || t.unknownModel}</small>
                </span>
                <span className={`dot ${isOnline(device.online) ? 'online' : 'offline'}`}></span>
              </button>
            ))}
          </div>
        </aside>

        <section className="workspace">
          <section className="hero-panel">
            <div className="hero-copy">
              <span className="eyebrow">{t.selectedDevice}</span>
              <h2>{selectedDevice?.nickname || selectedDevice?.name || t.noMowerSelected}</h2>
              <p>{selectedDevice?.id || t.loadDevices}</p>
            </div>
            <div className="hero-visual" aria-hidden="true">
              <div className="mower-mark">
                <span></span>
              </div>
              <div className="signal-lines">
                <span></span>
                <span></span>
                <span></span>
              </div>
            </div>
            <div className="hero-metrics">
              <Metric label={t.battery} value={formatBattery(detail?.batteryLevel)} />
              <Metric
                label={t.status}
                value={statusLabel(detail?.status, language)}
                tone={detail?.status ? statusTone[detail.status] : undefined}
              />
              <Metric label={t.network} value={networkLabel(detail?.network?.usedNetwork)} />
            </div>
          </section>

          <section className="content-grid">
            <article className="surface detail-surface">
              <div className="panel-heading">
                <div>
                  <span className="eyebrow">{t.telemetry}</span>
                  <h3>{t.deviceDetails}</h3>
                </div>
                {detailLoading && <span className="loading-pill">{t.syncing}</span>}
              </div>

              {detail ? (
                <dl className="detail-grid">
                  <DataPoint label={t.name} value={detail.name || '--'} />
                  <DataPoint label={t.model} value={detail.model || '--'} />
                  <DataPoint label={t.version} value={detail.version || '--'} />
                  <DataPoint label={t.online} value={onlineLabel(detail.online, language)} />
                  <DataPoint label={t.charge} value={chargeLabel(detail.chargeStatus, language)} />
                  <DataPoint label={t.wifiRssi} value={rssiLabel(detail.network?.wifiRssi)} />
                  <DataPoint label={t.cellularRssi} value={rssiLabel(detail.network?.cellularRssi)} />
                  <DataPoint label={t.source} value={t.liveApi} />
                </dl>
              ) : (
                <div className="empty-state">{t.selectMower}</div>
              )}
            </article>

            <article className="surface action-surface">
              <div className="panel-heading">
                <div>
                  <span className="eyebrow">{t.command}</span>
                  <h3>{t.workAction}</h3>
                </div>
              </div>

              <label className="field-label">
                {t.action}
                <select value={selectedAction} onChange={(event) => setSelectedAction(event.target.value as WorkAction)}>
                  {actions.map((action) => (
                    <option key={action.value} value={action.value}>
                      {action.label}
                    </option>
                  ))}
                </select>
              </label>

              <p className="action-description">
                {actions.find((action) => action.value === selectedAction)?.description}
              </p>

              <label className="field-label">
                {t.task}
                <select
                  value={selectedTaskName}
                  onChange={(event) => setSelectedTaskName(event.target.value)}
                  disabled={tasks.length === 0}
                >
                  {tasks.length === 0 && <option value="">{t.noPlans}</option>}
                  {tasks.map((task) => (
                    <option key={task.taskId} value={task.taskName}>
                      {task.taskName}
                    </option>
                  ))}
                </select>
              </label>

              <button className="primary-button" onClick={() => void sendAction()} disabled={!selectedId}>
                {t.sendCommand}
              </button>
            </article>
          </section>

          <section className="surface">
            <div className="panel-heading">
              <div>
                <span className="eyebrow">{t.plan}</span>
                <h3>{t.availableTasks}</h3>
              </div>
              <span className="count-pill">{tasks.length}</span>
            </div>
            <div className="task-list">
              {tasks.length === 0 && <div className="empty-state">{t.noTasks}</div>}
              {tasks.map((task) => (
                <div key={task.taskId} className="task-row">
                  <span>{task.taskName}</span>
                  <code>{task.taskId}</code>
                </div>
              ))}
            </div>
          </section>
        </section>
      </section>
    </main>
  )
}

function Metric({ label, value, tone }: { label: string; value: string; tone?: string }) {
  return (
    <div className={`metric ${tone || ''}`}>
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  )
}

function DataPoint({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <dt>{label}</dt>
      <dd>{value}</dd>
    </div>
  )
}

async function readApi<T>(url: string, init?: RequestInit): Promise<T> {
  const response = await fetch(url, init)
  if (!response.ok) {
    throw new Error(`HTTP ${response.status}`)
  }
  return (await response.json()) as T
}

function errorMessage(err: unknown) {
  return err instanceof Error ? err.message : 'Unexpected error'
}

function asArray<T>(value: T[] | null | undefined) {
  return Array.isArray(value) ? value : []
}

function initials(value: string) {
  return value
    .split(/\s+/)
    .map((part) => part[0])
    .join('')
    .slice(0, 2)
    .toUpperCase()
}

function isOnline(value: DeviceOnlineStatus | number) {
  return value === 'Online' || value === 1
}

function onlineLabel(value: DeviceOnlineStatus | number, language: Language) {
  return isOnline(value) ? copy[language].onlineValue : copy[language].offlineValue
}

function isCharging(value: DeviceChargeStatus | number) {
  return value === 'Charging' || value === 1
}

function chargeLabel(value: DeviceChargeStatus | number, language: Language) {
  if (isCharging(value)) return copy[language].charging
  if (value === 'NotCharging' || value === 0) return copy[language].notCharging
  return `${copy[language].statusValue} ${value}`
}

function statusLabel(value: DeviceStatus | string | null | undefined, language: Language) {
  if (!value) return '--'
  return statusCopy[language][value] ?? value
}

function formatBattery(value?: number | null) {
  return typeof value === 'number' ? `${value}%` : '--'
}

function rssiLabel(value?: number | null) {
  return typeof value === 'number' ? `${value} dBm` : '--'
}

function networkLabel(value?: DeviceNetworkType) {
  if (value === '1' || value === 'Wifi') return 'Wi-Fi'
  if (value === '2' || value === 'Cellular') return '4G'
  return '--'
}

export default App
