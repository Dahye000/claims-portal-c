import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // 개발 중에는 /api 로 시작하는 요청을 ASP.NET Core 서버로 넘긴다.
    // 그래서 프론트 코드에는 서버 주소를 적지 않고 '/api/...' 만 쓰면 된다.
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
})
