// 모든 API 호출이 거쳐 가는 작은 fetch 래퍼.
// jQuery 의 $.ajax 를 한곳에서 감싸 쓰던 것과 같은 역할이다.
export async function apiGet<T>(path: string): Promise<T> {
  const response = await fetch(path, { headers: { Accept: 'application/json' } })
  if (!response.ok) {
    throw new Error(`GET ${path} failed with ${response.status}`)
  }
  return (await response.json()) as T
}
