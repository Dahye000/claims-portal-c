// 서버 HealthController 가 돌려주는 JSON 의 모양을 TypeScript 타입으로 적어 둔다.
export interface HealthResponse {
  status: string
  timeUtc: string
}
