import { useEffect, useState } from 'react'
import { apiGet } from '../../api/client'
import type { HealthResponse } from '../../types/health'

// 화면이 처음 그려질 때 서버 상태를 한 번 물어보고 결과를 보여 주는 컴포넌트.
export function HealthStatus() {
  const [health, setHealth] = useState<HealthResponse | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    apiGet<HealthResponse>('/api/health')
      .then(setHealth)
      .catch((e: Error) => setError(e.message))
  }, [])

  if (error) return <p className="status status--error">API 연결 실패: {error}</p>
  if (!health) return <p className="status">API 확인 중...</p>
  return <p className="status status--ok">API 상태: {health.status}</p>
}
